using System;
using System.Collections;
using PurrNet;
using System;
using System.Collections.Generic;
using PurrNet.Modules;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : NetworkBehaviour
{
    public static event Action<int, int> OnScoreChanged;

    public enum MatchPhase
    {
        Normal = 0,
        SuddenDeath = 1
    }

    private static GameManager _instance = null;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameManager[] lInstances = FindObjectsByType<GameManager>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (GameManager lCandidate in lInstances)
                {
                    if (lCandidate != null && lCandidate.isSpawned)
                    {
                        _instance = lCandidate;
                        break;
                    }
                }

                if (_instance == null)
                    _instance = FindFirstObjectByType<GameManager>();
            }

            return _instance;
        }
        private set
        {
            if (_instance != null)
            {
                Destroy(value.gameObject);
                return;
            }
            _instance = value;
        }
    }

    [SerializeField] private FTUEManager _ftueManager;

    [Header("Game Setting")] [SerializeField, Min(1f)]
    private float _normalPhaseDurationSeconds = 60f;

   [SerializeField]  private bool _autoStartBall = false;
    [SerializeField, Min(0f)] private float _timeBeforPuleBall;

    [Header("Effect")] [Header("Ball")] [SerializeField]
    private CanonBall _ballFactorys;

    [SerializeField, Min(0f)] private AnimationCurve _rollCanonTimeCurve;

    [SerializeField, Min(0)] private int _delayToFire = 3;
    [SerializeField, Min(0f)] private int _minRollTick;
    [SerializeField, Min(0f)] private int _maxRollTick;
    [Header("Team")] [SerializeField] private Transform _trueTeamPointSpawn;
    [SerializeField] private Transform _falsTeamPointSpawn;

    private int _roundCout = 0;
    private HashSet<Player> _playersInRoom = new();
    public HashSet<Player> PlayersInRound { get; private set; }
    private bool _teamChoice;
    private bool _TeamChoice => _teamChoice = !_teamChoice;
    private int _trueTeamPoint;
    private int _falsTeamPoint;
    private MatchPhase _currentPhase = MatchPhase.Normal;
    private long _normalPhaseStartTimestampMs;
    private long _normalPhaseEndTimestampMs;
    private bool _isRoundTimerRunning;

    private RoomsPlacer _roomPlacer;

    public MatchPhase CurrentPhase => _currentPhase;
    public bool IsNormalPhase => _currentPhase == MatchPhase.Normal;
    public bool IsSuddenDeathPhase => _currentPhase == MatchPhase.SuddenDeath;
    public bool IsRoundTimerRunning => _isRoundTimerRunning;
    public float RemainingRoundTimeSeconds => Mathf.Max(0f, (_normalPhaseEndTimestampMs - GetCurrentUnixTimeMs()) / 1000f);
    public int RedTeamWins => _trueTeamPoint;
    public int GreenTeamWins => _falsTeamPoint;

    public static event Action<bool> onTeamWin;
    public static event Action onSuddenDeath;

    private void Awake()
    {
        Instance = this;
    }

    protected override void OnDestroy()
    {
        if (_instance == this)
            _instance = null;

        base.OnDestroy();
    }

    private void Update()
    {
        if (!isServer || !_isRoundTimerRunning || !IsNormalPhase)
            return;

        if (GetCurrentUnixTimeMs() < _normalPhaseEndTimestampMs)
            return;

        EnterSuddenDeathServer();
    }

    protected override void OnSpawned()
    {
        if (isServer)
            _roomPlacer = RoomsPlacer.Instance;
    }

    public void ExitFtue()
    {
        ExitFTUE(InstanceHandler.NetworkManager.localPlayer);
    }
    [ServerRpc]
    private void ExitFTUE(PlayerID pPId)
    {
        networkManager.sceneModule.UnloadSceneAsync(SceneLoader.ftueSceneID);
            
        ScenePlayersModule scenePlayers = networkManager.GetModule<ScenePlayersModule>(true);
        scenePlayers.MovePlayerToSingleScene(pPId, SceneLoader._menuSceneID);
    }
    // ─── AddPlayer ───────────────────────────────────────────────
    [ServerRpc(requireOwnership: false)]
    public void AddPlayer(Player pPlayer)
    {
        Debug.Log($"[GameManager][Server] AddPlayer called | player={pPlayer.name} | roomSize={_playersInRoom.Count} | maxPlayers={_roomPlacer?.MaxPlayers}");

        if (IsFull())
        {
            _roomPlacer.ExitRoom(pPlayer.PlayerID);
            return;
        }

        SetFTUEObs(pPlayer);

        bool team = _TeamChoice;
        SetTeam(pPlayer, team);

        _playersInRoom.Add(pPlayer);
        SetActivePlayer(pPlayer, false);

        if (!IsFull())
            return;

        SetRoom();
        PlayRoom();
    }

    [ObserversRpc]
    private void SetFTUEObs(Player pPlayer) => _ftueManager?.SetPlayer(pPlayer);

    // ─── SetTeam ─────────────────────────────────────────────────
    [ObserversRpc(runLocally: true)]
    private void SetTeam(Player pPlayer, bool pTeam)
    {
        pPlayer.SetTeam(pTeam);
    }

    // ─── SetRoom ─────────────────────────────────────────────────
    [ObserversRpc(runLocally: true)]
    private void SetRoom()
    {
        PlayersInRound = new HashSet<Player>(_playersInRoom);
        
        foreach (Player p in PlayersInRound)
            SetActivePlayer(p, true);

        if (isServer)
            StartNormalPhaseServer();
    }

    // ─── PlayRoom ────────────────────────────────────────────────
    [ObserversRpc(runLocally: true)]
    private void PlayRoom()
    {
        if (PlayersInRound == null)
            return;

        ResetPoint();

        foreach (Player p in PlayersInRound)
            SetActivePlayer(p, true);

        if (isServer && _autoStartBall) StartTimer();
        //StartBall();
    }

    public void StartTimer()
    {
        if (!isServer)
            return;

        StartCoroutine(Timer(_delayToFire, FireBall));
    }
    private void ResetPoint() => _trueTeamPoint = _falsTeamPoint = 0;
    private Coroutine _RollCoroutine = null;

    // [ObserversRpc]
    // private void StartBall()
    // {
    //     // _RollCoroutine = StartCoroutine(CanonRoll(_timeBeforPuleBall, FireBall,
    //     //     Random.Range(_minRollTick, _maxRollTick), Random.Range(0, _ballFactorys.Length)));
    // }

    private void FireBall()
    {
        if (!isServer || _ballFactorys == null)
            return;

        _ballFactorys.SpawnBall(transform);
    }

    // private IEnumerator CanonRoll(float pDelay, Action<int> pAction, int pNTick, int pStartCanonIndex)
    // {
    //     float lIncrement = 1f / (float)pNTick;
    //     int lTickCount = 0;
    //     float lCurrentRatio = 0f;
//
    //     while (lCurrentRatio <= 1f)
    //     {
    //         yield return new WaitForSecondsRealtime(_rollCanonTimeCurve.Evaluate(lCurrentRatio));
    //         lCurrentRatio += lIncrement;
    //         lTickCount++;
    //         pStartCanonIndex = (pStartCanonIndex + 1) % _ballFactorys.Length;
    //         _ballFactorys[pStartCanonIndex].TickEffect();
    //     }
//
    //     SelectCanonForAllServ(pStartCanonIndex);
    //     yield return new WaitForSecondsRealtime(_delayToFire);
    //     pAction?.Invoke(pStartCanonIndex);
    //     yield break;
    // }

    private IEnumerator Timer(int pDelay, Action pAction)
    {
        while (pDelay >= 0)
        {
            PrintTimer(pDelay);
            yield return new WaitForSecondsRealtime(1f);
            pDelay--;
        }

        pAction?.Invoke();
    }

    [ObserversRpc]
    private void PrintTimer(int pTime)
    {
        Debug.Log($"[GameManager][Observers] Timer {pTime}");
    }
    // [ServerRpc]
    // private void SelectCanonForAllServ(int pIndex) => SelectCanonForAllClient(pIndex);
//
    // [ObserversRpc]
    // private void SelectCanonForAllClient(int pIndex)
    // {
    //     if (_RollCoroutine != null) StopCoroutine(_RollCoroutine);
    //     _ballFactorys[pIndex].TickEffect();
    // }

    // ─── Kill ────────────────────────────────────────────────────
    [ServerRpc(requireOwnership: false)]
    public void Kill(Player pPlayer)
    {
        if (PlayersInRound == null)
        {
            return;
        }

        if (!PlayersInRound.Contains(pPlayer))
        {
            return;
        }

        PlayersInRound.Remove(pPlayer);

        SetActivePlayer(pPlayer, false);

        bool allDead = AllPlayerTeamDead(pPlayer.team);

        if (!allDead) return;

        EndRound(!pPlayer.team);
    }

    // ─── EndRound ────────────────────────────────────────────────
    private void EndRound(bool pVictoryTeam)
    {
        StopRoundPhaseServer();
        _roundCout++;
        bool lMatchIsOver;

        if (pVictoryTeam)
        {
            _trueTeamPoint++;
            lMatchIsOver = _trueTeamPoint >= 2;
        }
        else
        {
            _falsTeamPoint++;
            lMatchIsOver = _falsTeamPoint >= 2;
        }

        SyncScoreUI(_trueTeamPoint, _falsTeamPoint);

        if (lMatchIsOver)
        {
            Victory(pVictoryTeam);
            return;
        }

        SetRoom();
    }

    // ─── Victory ─────────────────────────────────────────────────
    private void Victory(bool pVictoryTeam)
    {
        StopRoundPhaseServer();
    }

    // ─── SetActivePlayer ─────────────────────────────────────────
    [ObserversRpc(runLocally: true)]
    private void SetActivePlayer(Player pPlayer, bool pState)
    {
        pPlayer.gameObject.SetActive(pState);
    }

    [SerializeField] private int _maxPlayer = 0;

    // ─── Helpers ─────────────────────────────────────────────────
    private bool IsFull()
    {
        int lN = (_maxPlayer != 0) ? _maxPlayer : _roomPlacer.MaxPlayers;
        bool full = _playersInRoom.Count >= lN;
        return full;
    }

    private bool AllPlayerTeamDead(bool pTeam)
    {
        foreach (Player p in PlayersInRound)
            if (p.team == pTeam) return false;
        return true;
    }

    [ServerRpc(requireOwnership: false)]
    public void Quite(PlayerID pPID, RPCInfo pInfo = default)
    {
        PlayerID lPlayerId = pInfo.sender.isServer && !pPID.isServer ? pPID : pInfo.sender;
        RoomsPlacer.Instance.ExitRoom(lPlayerId);
    }

    private void StartNormalPhaseServer()
    {
        long lStartTimestampMs = GetCurrentUnixTimeMs();
        long lEndTimestampMs = lStartTimestampMs + Mathf.RoundToInt(_normalPhaseDurationSeconds * 1000f);
        ApplyMatchPhase((int)MatchPhase.Normal, lStartTimestampMs, lEndTimestampMs, true);
    }

    private void EnterSuddenDeathServer()
    {
        if (IsSuddenDeathPhase)
            return;

        ApplyMatchPhase((int)MatchPhase.SuddenDeath, _normalPhaseStartTimestampMs, _normalPhaseEndTimestampMs, false);
        onSuddenDeath?.Invoke();
    }

    private void StopRoundPhaseServer()
    {
        ApplyMatchPhase((int)MatchPhase.Normal, 0L, 0L, false);
    }

    [ObserversRpc(runLocally: true)]
    private void SyncScoreUI(int pRedTeamWins, int pGreenTeamWins)
    {
        OnScoreChanged?.Invoke(pRedTeamWins, pGreenTeamWins);
    }

    [ObserversRpc(runLocally: true)]
    private void ApplyMatchPhase(int pPhase, long pStartTimestampMs, long pEndTimestampMs, bool pIsRoundTimerRunning)
    {
        _currentPhase = (MatchPhase)pPhase;
        _normalPhaseStartTimestampMs = pStartTimestampMs;
        _normalPhaseEndTimestampMs = pEndTimestampMs;
        _isRoundTimerRunning = pIsRoundTimerRunning;
    }

    private static long GetCurrentUnixTimeMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

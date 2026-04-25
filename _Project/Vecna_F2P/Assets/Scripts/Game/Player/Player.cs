using System;
using Com.IsartDigital.F2P.Player.PlayerProfiles;
using PurrNet;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private PlayerArchitecture _PlayerProfile;
    [SerializeField] private GameObject _teamColorTarget;
    [SerializeField] public GameObject pastille;

    private GameManager _GameManager;
    private PlayerShieldReleaseEffect _shieldReleaseEffect;
    public static Action DoPushBall;
    public static Action<Player> DoDie;
    public PlayerID PlayerID { get; private set; }
    public bool team;
    public Color teamColor;
    public Color TeamColor => team ? Color.red : Color.green;
    public PlayerArchitecture Profile => _PlayerProfile;
    [SerializeField] private bool _isPlayable = true;

    private void Awake()
    {
        _shieldReleaseEffect = _PlayerProfile.CreateShieldReleaseEffectInstance(this);
        RefreshTeamColor();
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        PlayerID = owner ?? localPlayerForced;
        enabled = isOwner;
        _GameManager = GameManager.Instance;
        if (isOwner && _GameManager != null)
            _GameManager.AddPlayer(this);

        if (!isOwner) pastille.SetActive(false);
        RefreshTeamColor();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            Deads();
    }

    public void HitDamage()
    {
        _GameManager.Kill(this);
        DoDie?.Invoke(this);
    }

    public void Deads()
    {
        _GameManager.Kill(this);
    }

    public void InvokeShieldReleaseEffect(Shield pShield, LogicBall pBall)
    {
        _shieldReleaseEffect?.Trigger(pShield, pBall);
    }

    public void SetTeam(bool pTeam)
    {
        team = pTeam;
        RefreshTeamColor();
    }

    public void RefreshTeamColor()
    {
        teamColor = TeamColor;

        Renderer lRenderer = GetTeamRenderer();
        if (lRenderer != null)
            lRenderer.material.color = teamColor;
    }

    private Renderer GetTeamRenderer()
    {
        GameObject lTarget = _teamColorTarget != null ? _teamColorTarget : gameObject;
        return lTarget.GetComponent<Renderer>();
    }

    private new void OnDestroy()
    {
        if (_shieldReleaseEffect != null)
            Destroy(_shieldReleaseEffect);
    }
}
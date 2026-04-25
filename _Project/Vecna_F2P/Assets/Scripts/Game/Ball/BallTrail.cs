using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(LogicBall))]
public sealed class BallTrail : MonoBehaviour
{
    [Header("Trail")]
    [SerializeField] private bool _enableTrail = true;
    [SerializeField] private float _trailTime = 0.3f;
    [SerializeField] private float _trailStartWidth = 0.28f;
    [SerializeField] private float _trailEndWidth = 0.04f;
    [SerializeField] private float _trailMinVertexDistance = 0.05f;
    [SerializeField] private float _teleportClearDistance = 1.4f;

    [Header("Color")]
    [SerializeField, Range(0f, 1f)] private float _headHighlight = 0.5f;
    [SerializeField, Range(0f, 1f)] private float _bodyAlpha = 0.35f;

    private static Material _sharedTrailMaterial;

    private LogicBall _logicBall;
    private Renderer _ballRenderer;
    private TrailRenderer _trailRenderer;
    private Vector3 _lastPosition;
    private Color _lastColor;
    private bool _hasLastPosition;
    private bool _wasAttachedToShield;

    private void Awake()
    {
        CacheComponents();
        SetupTrailRenderer();
        ApplyTrailColor(GetBallColor(), true);
    }

    private void OnEnable()
    {
        CacheComponents();
        SetupTrailRenderer();
        ClearTrail();
        _lastPosition = transform.position;
        _hasLastPosition = true;
        _wasAttachedToShield = IsAttachedToShield();
        ApplyTrailColor(GetBallColor(), true);
    }

    private void OnDisable()
    {
        ClearTrail();
    }

    private void LateUpdate()
    {
        if (!_enableTrail)
        {
            SetEmission(false);
            return;
        }

        if (!CacheComponents())
            return;

        Color lCurrentColor = GetBallColor();
        if (!ApproximatelyEqual(lCurrentColor, _lastColor))
            ApplyTrailColor(lCurrentColor, false);

        bool lIsAttachedToShield = IsAttachedToShield();
        Vector3 lCurrentPosition = transform.position;

        if (lIsAttachedToShield)
        {
            if (!_wasAttachedToShield)
                ClearTrail();

            SetEmission(false);
        }
        else
        {
            float lMovedDistance = _hasLastPosition ? Vector3.Distance(_lastPosition, lCurrentPosition) : 0f;

            if (_hasLastPosition && lMovedDistance > _teleportClearDistance)
                ClearTrail();

            SetEmission(lMovedDistance > 0.0001f);
        }

        _lastPosition = lCurrentPosition;
        _hasLastPosition = true;
        _wasAttachedToShield = lIsAttachedToShield;
    }

    private bool CacheComponents()
    {
        if (_logicBall == null)
            _logicBall = GetComponent<LogicBall>();

        if (_ballRenderer == null)
            _ballRenderer = GetComponent<Renderer>();

        if (_trailRenderer == null)
            _trailRenderer = GetComponent<TrailRenderer>();

        return _logicBall != null && _ballRenderer != null;
    }

    private void SetupTrailRenderer()
    {
        if (!_enableTrail)
            return;

        if (_trailRenderer == null)
            _trailRenderer = gameObject.AddComponent<TrailRenderer>();

        _trailRenderer.time = _trailTime;
        _trailRenderer.minVertexDistance = _trailMinVertexDistance;
        _trailRenderer.widthCurve = AnimationCurve.EaseInOut(0f, _trailStartWidth, 1f, _trailEndWidth);
        _trailRenderer.alignment = LineAlignment.View;
        _trailRenderer.textureMode = LineTextureMode.Stretch;
        _trailRenderer.numCapVertices = 6;
        _trailRenderer.numCornerVertices = 2;
        _trailRenderer.shadowCastingMode = ShadowCastingMode.Off;
        _trailRenderer.receiveShadows = false;
        _trailRenderer.sharedMaterial = GetSharedTrailMaterial();
        _trailRenderer.emitting = false;
    }

    private void ApplyTrailColor(Color pBaseColor, bool pForceClear)
    {
        if (_trailRenderer == null)
            return;

        Color lHeadColor = Color.Lerp(pBaseColor, Color.white, _headHighlight);
        lHeadColor.a = 0.95f;

        Color lBodyColor = pBaseColor;
        lBodyColor.a = _bodyAlpha;

        Gradient lGradient = new Gradient();
        lGradient.SetKeys(
            new[]
            {
                new GradientColorKey(lHeadColor, 0f),
                new GradientColorKey(lBodyColor, 0.35f),
                new GradientColorKey(pBaseColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(lHeadColor.a, 0.08f),
                new GradientAlphaKey(lBodyColor.a, 0.55f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        _trailRenderer.colorGradient = lGradient;
        _lastColor = pBaseColor;

        if (pForceClear)
            ClearTrail();
    }

    private void SetEmission(bool pShouldEmit)
    {
        if (_trailRenderer == null || _trailRenderer.emitting == pShouldEmit)
            return;

        _trailRenderer.emitting = pShouldEmit;
    }

    private void ClearTrail()
    {
        if (_trailRenderer == null)
            return;

        _trailRenderer.emitting = false;
        _trailRenderer.Clear();
    }

    private bool IsAttachedToShield()
    {
        return _logicBall != null && _logicBall.isAttachedToShield;
    }

    private Color GetBallColor()
    {
        if (_ballRenderer == null)
            return Color.white;

        return _ballRenderer.material.color;
    }

    private static bool ApproximatelyEqual(Color pA, Color pB)
    {
        return Mathf.Abs(pA.r - pB.r) < 0.001f
            && Mathf.Abs(pA.g - pB.g) < 0.001f
            && Mathf.Abs(pA.b - pB.b) < 0.001f
            && Mathf.Abs(pA.a - pB.a) < 0.001f;
    }

    private static Material GetSharedTrailMaterial()
    {
        if (_sharedTrailMaterial != null)
            return _sharedTrailMaterial;

        Shader lShader = Shader.Find("Sprites/Default");
        if (lShader == null)
            lShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (lShader == null)
            lShader = Shader.Find("Unlit/Color");
        if (lShader == null)
            return null;

        _sharedTrailMaterial = new Material(lShader)
        {
            name = "BallTrail_Runtime"
        };
        _sharedTrailMaterial.hideFlags = HideFlags.HideAndDontSave;
        return _sharedTrailMaterial;
    }
}

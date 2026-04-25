using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(LogicBall))]
public sealed class BallBounceSquashStretch : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LogicBall _logicBall;
    [SerializeField] private Transform _visualTarget;
    [SerializeField] private Renderer _ballRenderer;
    [SerializeField] private MeshFilter _meshFilter;

    [Header("Timings")]
    [SerializeField, Min(0.01f)] private float _impactDuration = 0.05f;
    [SerializeField, Min(0.01f)] private float _reboundDuration = 0.09f;
    [SerializeField, Min(0.01f)] private float _settleDuration = 0.12f;

    [Header("Shape")]
    [SerializeField, Range(0f, 0.45f)] private float _impactSquash = 0.2f;
    [SerializeField, Range(0f, 0.45f)] private float _reboundStretch = 0.16f;

    private Sequence _squashSequence;
    private Transform _runtimeVisualTarget;
    private Quaternion _targetWorldRotation = Quaternion.identity;
    private Vector3 _baseScale = Vector3.one;
    private bool _lockVisualWorldRotation;

    private void Awake()
    {
        CacheReferences();
        EnsureVisualTarget();
        CacheBaseScale();
    }

    private void OnEnable()
    {
        CacheReferences();
        EnsureVisualTarget();
        CacheBaseScale();

        if (_logicBall != null)
            _logicBall.BounceReached += OnBallBounceReached;
    }

    private void OnDisable()
    {
        if (_logicBall != null)
            _logicBall.BounceReached -= OnBallBounceReached;

        KillSequenceAndReset();
    }

    private void LateUpdate()
    {
        if (_lockVisualWorldRotation && _visualTarget != null)
            _visualTarget.rotation = _targetWorldRotation;
    }

    private void OnValidate()
    {
        CacheReferences();
    }

    private void OnBallBounceReached(Vector3 pBouncePoint, Vector3 pBounceNormal)
    {
        if (_visualTarget == null || pBounceNormal.sqrMagnitude < 0.0001f)
            return;

        if (_squashSequence != null && _squashSequence.IsActive())
            _squashSequence.Kill(false);

        Vector3 lNormal = pBounceNormal.normalized;
        Vector3 lForwardOnSurface = Vector3.ProjectOnPlane(transform.forward, lNormal);
        if (lForwardOnSurface.sqrMagnitude < 0.0001f)
            lForwardOnSurface = Vector3.ProjectOnPlane(transform.right, lNormal);
        if (lForwardOnSurface.sqrMagnitude < 0.0001f)
            lForwardOnSurface = Vector3.Cross(lNormal, Vector3.forward);
        if (lForwardOnSurface.sqrMagnitude < 0.0001f)
            lForwardOnSurface = Vector3.Cross(lNormal, Vector3.right);

        _targetWorldRotation = Quaternion.LookRotation(lForwardOnSurface.normalized, lNormal);
        _lockVisualWorldRotation = true;
        _visualTarget.rotation = _targetWorldRotation;
        _visualTarget.position = transform.position;
        _visualTarget.localScale = _baseScale;

        Vector3 lImpactScale = ScaleBy(_baseScale, 1f + _impactSquash, 1f - _impactSquash, 1f + _impactSquash);
        Vector3 lReboundScale = ScaleBy(_baseScale, 1f - _reboundStretch, 1f + _reboundStretch, 1f - _reboundStretch);

        _squashSequence = DOTween.Sequence()
            .SetTarget(this)
            .Append(_visualTarget.DOScale(lImpactScale, _impactDuration).SetEase(Ease.OutQuad))
            .Append(_visualTarget.DOScale(lReboundScale, _reboundDuration).SetEase(Ease.OutQuad))
            .Append(_visualTarget.DOScale(_baseScale, _settleDuration).SetEase(Ease.OutSine))
            .OnUpdate(ApplyLockedRotation)
            .OnComplete(ResetVisual)
            .OnKill(OnSequenceKilled);
    }

    private void CacheReferences()
    {
        if (_logicBall == null)
            _logicBall = GetComponent<LogicBall>();

        if (_ballRenderer == null)
            _ballRenderer = GetComponent<Renderer>();

        if (_meshFilter == null)
            _meshFilter = GetComponent<MeshFilter>();
    }

    private void EnsureVisualTarget()
    {
        if (_visualTarget != null)
            return;

        if (_runtimeVisualTarget != null)
        {
            _visualTarget = _runtimeVisualTarget;
            return;
        }

        if (_ballRenderer == null || _meshFilter == null)
            return;

        GameObject lVisualObject = new GameObject("BallSquashVisual");
        lVisualObject.transform.SetParent(transform, false);
        lVisualObject.transform.localPosition = Vector3.zero;
        lVisualObject.transform.localRotation = Quaternion.identity;
        lVisualObject.transform.localScale = Vector3.one;

        MeshFilter lVisualMeshFilter = lVisualObject.AddComponent<MeshFilter>();
        lVisualMeshFilter.sharedMesh = _meshFilter.sharedMesh;

        MeshRenderer lVisualRenderer = lVisualObject.AddComponent<MeshRenderer>();
        CopyRendererSettings(_ballRenderer, lVisualRenderer);

        _ballRenderer.enabled = false;
        _runtimeVisualTarget = lVisualObject.transform;
        _visualTarget = _runtimeVisualTarget;
    }

    private void CacheBaseScale()
    {
        if (_visualTarget == null)
            return;

        _baseScale = _visualTarget.localScale;
    }

    private void ApplyLockedRotation()
    {
        if (_lockVisualWorldRotation && _visualTarget != null)
            _visualTarget.rotation = _targetWorldRotation;
    }

    private void KillSequenceAndReset()
    {
        if (_squashSequence != null && _squashSequence.IsActive())
            _squashSequence.Kill(false);
        else
            ResetVisual();
    }

    private void ResetVisual()
    {
        _lockVisualWorldRotation = false;

        if (_visualTarget == null)
            return;

        _visualTarget.localRotation = Quaternion.identity;
        _visualTarget.localScale = _baseScale;
    }

    private void OnSequenceKilled()
    {
        _squashSequence = null;

        if (!_lockVisualWorldRotation)
            return;

        ResetVisual();
    }

    private static Vector3 ScaleBy(Vector3 pBaseScale, float pX, float pY, float pZ)
    {
        return new Vector3(pBaseScale.x * pX, pBaseScale.y * pY, pBaseScale.z * pZ);
    }

    private static void CopyRendererSettings(Renderer pSource, MeshRenderer pTarget)
    {
        pTarget.sharedMaterials = pSource.materials;
        pTarget.shadowCastingMode = pSource.shadowCastingMode;
        pTarget.receiveShadows = pSource.receiveShadows;
        pTarget.lightProbeUsage = pSource.lightProbeUsage;
        pTarget.reflectionProbeUsage = pSource.reflectionProbeUsage;
        pTarget.allowOcclusionWhenDynamic = pSource.allowOcclusionWhenDynamic;
        pTarget.motionVectorGenerationMode = pSource.motionVectorGenerationMode;
        pTarget.renderingLayerMask = pSource.renderingLayerMask;
    }
}

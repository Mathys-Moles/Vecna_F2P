using System.Collections;
using UnityEngine;

namespace Com.IsartDigital.F2P.Juiciness
{
    public class Screenshake : MonoBehaviour
    {
        [SerializeField]
        private AnimationCurve _StrengthCurve;

        private Coroutine _Coroutine;

        public static Screenshake Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void StartCameraShake(float pDuration, float pIntensity)
        {
            if (_Coroutine != null)
                StopCoroutine(_Coroutine);

            StartCoroutine(CameraShake(pDuration, pIntensity));
        }

        private IEnumerator CameraShake(float pDuration, float pIntensity)
        {
            Vector3 lStartPosition = transform.position;
            float lElapsedTime = 0f;
            float lStrength;

            while (lElapsedTime < pDuration)
            {
                lElapsedTime += Time.deltaTime;
                lStrength = _StrengthCurve.Evaluate(lElapsedTime / pDuration);
                transform.position = lStartPosition + Random.insideUnitSphere * lStrength * pIntensity;

                yield return null;
            }

            transform.position = lStartPosition;
        }
    }
}
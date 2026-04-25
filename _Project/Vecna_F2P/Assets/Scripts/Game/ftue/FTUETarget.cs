using System.Collections;
using UnityEngine;

public class FTUETarget : MonoBehaviour
{
  [SerializeField] private float _timeToScaleSpawn = 0.6f;
  [SerializeField] private float _timeToScaleCollect = 0.6f;
[SerializeField] private ParticleSystem _particles;
[SerializeField]private bool _SpawnOnStart = false;
   private Vector3 _initScale;
   private Coroutine _coroutine = null;
   public bool isCollect = false;
   private void Start()
   {
      _initScale = transform.localScale;
      transform.localScale = Vector3.zero;
      if (_SpawnOnStart) Spawn();
   }
   [ContextMenu("Spawn")]
   public void Spawn()
   {
      if(_coroutine  != null) StopCoroutine(_coroutine);
      _coroutine = StartCoroutine(ScaleIt(_initScale, _timeToScaleSpawn));
   }
[ContextMenu("Collect")]
   public void Collect()
   {
      _particles.Play();
      isCollect =  true;
      if(_coroutine  != null) StopCoroutine(_coroutine);
      _coroutine = StartCoroutine(ScaleIt(Vector3.zero, _timeToScaleCollect));
   }

   private IEnumerator ScaleIt(Vector3 pNewScale, float time)
   {
      float lElapsedTime = 0f;
      float lRatio =0f;
      Vector3 lInitScale = transform.localScale;
      while (true)
      {
         lElapsedTime += Time.deltaTime;
         lRatio = lElapsedTime / time;
         transform.localScale = Vector3.Lerp(lInitScale, pNewScale, lRatio);
         if(lRatio >= 1f) break;
         yield return null;
      }

      _coroutine = null;
      yield return null;
   }
}

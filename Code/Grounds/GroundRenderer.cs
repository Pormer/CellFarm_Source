using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace Grounds
{
    public class GroundRenderer : MonoBehaviour
    {
        private static readonly int CenterPosHash = Shader.PropertyToID("_StartCenterPos");
        private static readonly int RadiusHash = Shader.PropertyToID("_Radius");
        private static readonly int BaseColorHash = Shader.PropertyToID("_BaseColor");
        
        public UnityEvent OnCreateComplete;
        
        private SpriteRenderer _spriter;
        private Material _material;

        private Coroutine _spawnCoroutine;
        
        private void Awake()
        {
            _spriter = GetComponent<SpriteRenderer>();
            _material = _spriter.material;

            _material.SetFloat(RadiusHash, 1.6f);
        }

        public void SetColor(Color color)
        {
            _material.SetColor(BaseColorHash, color);
        }

        public void HandleCreateGround(Vector2 point, float time)
        {
            _spawnCoroutine = StartCoroutine(CreateCoroutine(point, time));
        }

        private IEnumerator CreateCoroutine(Vector2 point, float time)
        {
            float currentTime = 0;
            float percent = 0;

            Vector2 pos = point - (Vector2)transform.position;
            
            _material.SetFloat(RadiusHash, 0f);
            _material.SetVector(CenterPosHash, pos);
            
            while (currentTime < time)
            {
                currentTime += Time.deltaTime;
                percent = Mathf.Clamp01(currentTime/time);

                _material.SetFloat(RadiusHash, percent*1.25f);
                
                yield return null;
            }
            _material.SetFloat(RadiusHash, 1.6f);
            
            OnCreateComplete?.Invoke();
        }
    } 
}
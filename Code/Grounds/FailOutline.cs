using System;
using DG.Tweening;
using UnityEngine;

namespace Grounds
{
    public class FailOutline : MonoBehaviour
    {
        [SerializeField] private float duration = 0.1f;
        private SpriteRenderer _spriter;

        private void Awake()
        {
            _spriter = GetComponent<SpriteRenderer>();
        }

        public void HandleFailEvent()
        {
            _spriter.DOFade(0.05f, duration).OnComplete((() =>
            {
                _spriter.DOFade(0, duration);
            }));
        }
    }
}
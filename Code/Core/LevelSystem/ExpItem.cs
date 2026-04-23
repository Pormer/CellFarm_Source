using System;
using System.Collections;
using System.Collections.Generic;
using Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Core.LevelSystem
{
    public class ExpItem : MonoBehaviour
    {
        public UnityEvent OnCollectEvent;
        
        [SerializeField] private GameEventChannelSO levelChannel;
        [SerializeField] private List<Sprite> spriteList;
        
        [SerializeField] private float collectingPower = 3;
        
        private SpriteRenderer _spriter;
        private float _expValue;
        private bool _isInit;
        private bool _isCollected;
        
        public void InitItem(float value)
        {
            _isInit = true;
            
            _spriter = GetComponent<SpriteRenderer>();
            
            _spriter.transform.localScale = Vector3.zero;
            _spriter.sprite = spriteList[Random.Range(0, spriteList.Count)];
            _spriter.transform.DOScale(0.5f, 1).SetEase(Ease.OutBack).OnComplete(() => _isInit = false);
            _expValue = value;
            
            DOVirtual.DelayedCall(15f, () =>
            {
                _spriter.DOFade(0, 0.5f).OnComplete(() => Destroy(gameObject));
            });
        }
        
        private void AddExp()
        {
            var evt = LevelEvents.AddExpEvent.Initializer(_expValue);
            levelChannel.RaiseEvent(evt);
        }

        public void Collect(Transform collector)
        {
            if (_isInit || _isCollected) return;
            
            StartCoroutine(CollectingCoroutine(collector));
        }

        private IEnumerator CollectingCoroutine(Transform collector)
        {
            _isCollected = true;
            
            float distance = Vector2.Distance(transform.position, collector.position);
            float time = distance / collectingPower;
            float currentTime = 0;

            while (currentTime <= time)
            {
                if (collector == null)
                {
                    _isCollected = false;
                    yield break;
                }
                
                currentTime += Time.deltaTime;
                float t = currentTime / time;
                transform.position = Vector3.Lerp(transform.position, collector.position, t*t);
                yield return null;
            }

            OnCollectEvent?.Invoke();
            AddExp();
            
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            DOTween.Kill(this);
        }
    }
}
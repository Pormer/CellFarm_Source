using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

namespace Grounds
{
    public class Ground : MonoBehaviour
    {
        [Header("Events")] public UnityEvent OnFailEvent;
        public UnityEvent<Color> OnPlantEvent;
        public UnityEvent<Color> OnHarvestEvent;
        public UnityEvent<Vector2, float> OnBuildEvent;
        public UnityEvent OnDropExpEvent;

        [Header("Datas")] [SerializeField] private GroundDataSO data;

        [Header("Layers")] [SerializeField] private GroundLayerType plantingLayer;
        [SerializeField] private GroundLayerType plantLayer;
        [SerializeField] private GroundLayerType emptyLayer;
        [SerializeField] private GroundLayerType createLayer;
        [SerializeField] private LayerMask unitLayer;
        [SerializeField] private Vector2 checkerSize;
        
        public bool IsCatch { get; set; }
        
        private int _levelMultiplier;

        public int LevelMultiplier
        {
            get => _levelMultiplier;
            set => _levelMultiplier = Mathf.Clamp(value, 1, data.maxCountOffset);
        }

        private int _currentMaxStackLevel;

        public int CurrentMaxStackLevel
        {
            get => _currentMaxStackLevel;
        }

        private int _level;

        public int Level //레벨 1부터 색이 표시된다.
        {
            get => _level;

            private set
            {
                _level = Mathf.Clamp(value, 0, CurrentMaxStackLevel);

                gameObject.layer = IsMaxStack ? (int)plantLayer : (IsEmpty ? (int)emptyLayer : (int)plantingLayer);
            }
        }

        private bool _isCreated;
        public bool IsCreated => _isCreated;
        public bool IsEmpty => _level <= 0;
        public bool IsStack => _currentMaxStackLevel > 1;
        public bool IsMaxStack => _currentMaxStackLevel <= _level;

        public void InitGround(int maxStackLevel)
        {
            _currentMaxStackLevel = maxStackLevel;
            LevelMultiplier = 1;
            Level = 0;
            OnHarvestEvent?.Invoke(data.stackColors[Level]);
        }

        public void Plant(bool isDirect = false, Vector2 hitPoint = new Vector2(), int power = 1)
        {
            if (!isDirect)
            {
                if (CheckInUnit() || _isCreated || IsCatch) //현재 자신 크기안에 유닛이 있다면
                {
                    OnFailEvent?.Invoke();
                    return;
                }

                if (IsEmpty) //첫생성 단계라면
                {
                    OnBuildEvent?.Invoke(hitPoint, data.CreateTime);
                    _isCreated = true;
                    gameObject.layer = (int)createLayer;
                    _level++;
                    ChangePlant(Level);
                    return;
                }
            }
            
            if (IsMaxStack) return;

            AddLevel(power);
            ChangePlant(Level);
        }

        public void Plant(Vector2 hitPoint, int power = 1)
        {
            Plant(false, hitPoint, power);
        }

        public void Plant(int power, bool isDirect = true)
        {
            Plant(isDirect, new Vector2(), power);
        }
        
        private void ChangePlant(int level)
        {
            if (IsMaxStack || !IsStack)
                OnPlantEvent?.Invoke(data.defaultColor);
            else
                OnPlantEvent?.Invoke(data.stackColors[level]);
        }

        public void Harvest(bool isDirect = false, int power = 1)
        {
            if (!isDirect)
            {
                if (CheckInUnit() || _isCreated || IsCatch)
                {
                    OnFailEvent?.Invoke();
                    return;
                }

                RemoveLevel(power);
            }
            else
                Level = 0;

            OnHarvestEvent?.Invoke(data.stackColors[Level]);

            if (!IsCatch)
                OnDropExpEvent?.Invoke();
        }

        public void Harvest(int power)
        {
            Harvest(false, power);
        }

        public bool CheckInUnit()
        {
            return Physics2D.OverlapBox(
                transform.position,
                checkerSize,
                0, unitLayer);
        }

        public void StackUpgrade(int maxStackLevel)
        {
            int temp = maxStackLevel;
            if (IsMaxStack)
                _level = temp;

            _currentMaxStackLevel = temp;
        }

        private void AddLevel(int power = 1, bool isDirect = false)
        {
            Level = _level + power * (isDirect ? 1 : _levelMultiplier);
        }

        private void RemoveLevel(int power = 1)
        {
            Level = _level - power;
        }

        public void SetCountOffset(int maxOffset)
        {
            LevelMultiplier = maxOffset;
        }

        public void HandleEndCreate()
        {
            _isCreated = false;
            Level = _level;
        }

        #region test section

        [ContextMenu("Add")]
        private void TestAddGround()
        {
            Plant(true);
        }

        [ContextMenu("Remove")]
        private void TestRemoveGround()
        {
            Harvest();
        }

        #endregion
        
        #if UNITY_EDITOR

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, checkerSize);
        }

#endif
    }
}
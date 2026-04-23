using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;
using Work.HN.Code.Events.ScriptableObjects;
using Work.HS.Code.Upgrade;
using Random = UnityEngine.Random;

namespace Grounds
{
    [Provide]
    public class GroundManager : MonoSingleton<GroundManager>, IDependencyProvider
    {
        public UnityEvent OnStartBuildGroundsEvent;
        public UnityEvent OnBuildGroundsEvent;

        [Header("Events")]
        [SerializeField] private UpgradeDataSO landSizeUpgradeData;
        [SerializeField] private UpgradeDataSO stackGroundUpgradeData;
        [SerializeField] private UpgradeDataSO createTimeUpgradeData;

        [SerializeField] private RainDataSO rainData;
        [SerializeField] private SnowStormDataSO snowStormData;
        
        [Header("Datas")]
        [SerializeField] private GroundDataSO data;
        [SerializeField] private Ground groundPrefab;
        [SerializeField] private Transform wallPrefab;
        [SerializeField] private Transform centerTrm;

        [SerializeField] private int currentMaxStackLevel = 1;

        [SerializeField] private float createTimeOffsetPercent;

        [Inject] private EventManager _eventM;
        
        private int CurrentMaxStackLevel
        {
            get => currentMaxStackLevel;
            set => currentMaxStackLevel = Mathf.Clamp(value, 1, data.maxPlantCount);
        }

        public Vector2Int LandSize => _landSize;
        [SerializeField] private Vector2Int _landSize;

        private Dictionary<Vector2Int, Ground> _landDic;
        private List<Transform> _wallList;

        private void Awake()
        {
            _landDic = new Dictionary<Vector2Int, Ground>();
            _wallList = new List<Transform>();

            data.createTime = 3;
            data.createTimeOffsetPercent = 1;

            landSizeUpgradeData.OnUpgradeEvent += HandleLandSizeUpgrade;
            stackGroundUpgradeData.OnUpgradeEvent += HandleStackGroundUpgrade;
            createTimeUpgradeData.OnUpgradeEvent += HandleCreateTimeUpgrade;
            
            _eventM.AddListener<RainDataSO>(rainData, HandleRainEvent);
            _eventM.AddListener<SnowStormDataSO>(snowStormData, HandleSnowStormEvent);
        }

        private void Start()
        {
            int minX = -_landSize.x / 2;
            int maxX = _landSize.x / 2;
            int minY = -_landSize.y / 2;
            int maxY = _landSize.y / 2;

            BuildGrounds(minY, maxY, minX, maxX);

            //시작 땅 제공
            _landDic.ToList()
                .FindAll(g => g.Key.x > centerTrm.position.x)
                .ForEach(pair => pair.Value.Plant(true));
            
            OnStartBuildGroundsEvent?.Invoke();
        }
        
        private void OnDestroy()
        {
            landSizeUpgradeData.OnUpgradeEvent -= HandleLandSizeUpgrade;
            stackGroundUpgradeData.OnUpgradeEvent -= HandleStackGroundUpgrade;
            
            _eventM.RemoveListener<RainDataSO>(rainData, HandleRainEvent);
            _eventM.RemoveListener<SnowStormDataSO>(snowStormData, HandleSnowStormEvent);
        }

        public void SetLandSize(Vector2Int size)
        {
            if (size.x % 2 == 0 || size.y % 2 == 0) return; //짝수면 안됌
            if (_landSize.x >= size.x || _landSize.y >= size.y) return; //원래 크기보다 작거나 같으면 안됌

            int minX = -size.x / 2;
            int maxX = size.x / 2;
            int minY = -size.y / 2;
            int maxY = size.y / 2;

            BuildGrounds(minY, maxY, minX, maxX);

            _landSize = size;
            
            OnBuildGroundsEvent?.Invoke();
        }

        public List<Ground> GetGrounds() => _landDic.Values.ToList();
        public List<Ground> GetEmptyGrounds() => _landDic.Values.ToList().FindAll(g => g.IsEmpty && !g.CheckInUnit());
        public List<Ground> GetPlantGrounds() => _landDic.Values.ToList().FindAll(g => !g.IsCreated && !g.IsEmpty && !g.CheckInUnit());
        public List<Ground> GetCanSpawnGrounds() => _landDic.Values.ToList().FindAll(g => !g.CheckInUnit() && !g.IsCreated);

        private void HandleStackGroundUpgrade()
        {
            SetBuildLevel();
        }

        private void HandleLandSizeUpgrade()
        {
            SetLandSize(new Vector2Int(9, 5));
        }
        
        private void HandleCreateTimeUpgrade()
        {
            float temp = data.createTime;
            data.createTime -= temp * (createTimeUpgradeData.currentLevel * 0.1f);
        }
        
        private async void HandleRainEvent(RainDataSO evt)
        {
            float temp = data.createTimeOffsetPercent;
            data.createTimeOffsetPercent = evt.groundBuffMultiplier;
            await Awaitable.WaitForSecondsAsync(evt.duration);
            data.createTimeOffsetPercent = temp;
        }
        
        private void HandleSnowStormEvent(SnowStormDataSO evt)
        {
            StartCoroutine(SnowEventCoroutine(evt.groundDeletePercent, evt.duration));
        }

        private IEnumerator SnowEventCoroutine(float percent, float duration)
        {
            int cnt = (int)duration/5;
            
            for (int i = 0; i < cnt; i++)
            {
                yield return new WaitForSeconds(5f);
                
                if (Random.value < percent)
                {
                    var list = GetCanSpawnGrounds().Where(g => !g.IsEmpty).ToList();

                    int idx = Random.Range(0, list.Count);
                    list[idx].Harvest(list[idx].Level);
                }
            }
        }
        
        private void SetBuildLevel()
        {
            CurrentMaxStackLevel++;
            foreach (var pair in _landDic)
            {
                pair.Value.StackUpgrade(CurrentMaxStackLevel);
            }
        }

        private void BuildGrounds(int minY, int maxY, int minX, int maxX)
        {
            RemoveWalls();
            
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (_landDic.ContainsKey(pos)) continue;

                    var item = Instantiate(groundPrefab, transform);

                    Vector3 worldPos = (Vector2)centerTrm.position + pos;
                    item.transform.position = worldPos;
                    item.InitGround(CurrentMaxStackLevel);

                    _landDic.Add(pos, item);
                }
            }

            BuildWalls(minY - 1, maxY + 1, minX - 1, maxX + 1);
            
            OnBuildGroundsEvent?.Invoke();
        }
        
        private void BuildWalls(int minY, int maxY, int minX, int maxX)
        {
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (_landDic.ContainsKey(pos)) continue;

                    var item = Instantiate(wallPrefab, transform);

                    Vector3 worldPos = (Vector2)centerTrm.position + pos;
                    item.position = worldPos;
                    
                    _wallList.Add(item);
                }
            }
        }

        private void RemoveWalls()
        {
            foreach (var wall in _wallList)
            {
                Destroy(wall.gameObject);
            }
            
            _wallList.Clear();
        }

        #region test section

        [ContextMenu("LandUpgrade")]
        private void TestSetLandUpgrade()
        {
            SetLandSize(new Vector2Int(9, 5));
        }

        [ContextMenu("Upgrades")]
        private void TestRemoveGround()
        {
            SetBuildLevel();
        }

        #endregion
    }
}
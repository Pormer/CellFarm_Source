using System;
using Core.EventSystems;
using UnityEngine;
using UnityEngine.Events;
using Work.HN.Code.Dependencies;
using Work.HN.Code.Events;
using Work.HN.Code.Events.ScriptableObjects;
using Work.HS.Code.Upgrade;
using Random = UnityEngine.Random;

namespace Core.LevelSystem
{
    public class LevelManager : MonoSingleton<LevelManager>
    {
        public UnityEvent OnLevelUp;
        
        [Header("Events")]
        [SerializeField] private GameEventChannelSO levelChannel;
        [SerializeField] private UpgradeDataSO dropExpCountUpgradeData;
        [SerializeField] private UpgradeDataSO bonusExpPercentUpgradeData;

        [SerializeField] private DroughtDataSO droughtData;
        [SerializeField] private SunnyDataSO sunnyData;
        
        [Header("Datas")]
        [SerializeField] private float wantNextExp; //다음 레벨업에 필요한 Exp
        public float WantNextExp => wantNextExp;
        [SerializeField] private float wantExpMultiplier; //다음 Exp를 정할때 곱해줄 값
        [SerializeField] private float currentExp; //현재 Exp
        [SerializeField] private float bonusDropPer; // 100을 1로 간주한다.
        [SerializeField] private int defaultDropCount = 1;
        [SerializeField] private int bonusDropCount = 2;
        private float _dropExpPer = 1; //경험치가 나올 확률

        private int _dropExpValue = 1;
        public int DropExpValue => _dropExpValue;
        
        public int CurrentLevel { get; private set; } = 0;

        [Inject] private EventManager _eventM;
        
        public float CurrentExp
        {
            get => currentExp;
            set
            {
                currentExp = value;

                while (currentExp >= wantNextExp)
                {
                    var evt = LevelEvents.LevelUpEvent.Initializer(++CurrentLevel);
                    levelChannel.RaiseEvent(evt);
                    OnLevelUp?.Invoke();
                    currentExp -= wantNextExp;
                    wantNextExp *= wantExpMultiplier;
                }
            }
        }

        private void Awake()
        {
            levelChannel.AddListener<AddExpEvent>(HandleAddExp);
            dropExpCountUpgradeData.OnUpgradeEvent += HandleUpgradeDropExpCount;
            bonusExpPercentUpgradeData.OnUpgradeEvent += HandleUpdateBonusExpPercent;
            
            _eventM.AddListener<DroughtDataSO>(droughtData, HandleDroughtEvent);
            _eventM.AddListener<SunnyDataSO>(sunnyData, HandleSunnyEvent);
        }

        private void OnDestroy()
        {
            levelChannel.RemoveListener<AddExpEvent>(HandleAddExp);
            dropExpCountUpgradeData.OnUpgradeEvent -= HandleUpgradeDropExpCount;
            bonusExpPercentUpgradeData.OnUpgradeEvent -= HandleUpdateBonusExpPercent;
            
            _eventM.RemoveListener<DroughtDataSO>(droughtData, HandleDroughtEvent);
            _eventM.RemoveListener<SunnyDataSO>(sunnyData, HandleSunnyEvent);
        }

        private void HandleAddExp(AddExpEvent evt)
        {
            CurrentExp += evt.exp;
        }

        public int RandomDropExpCount()
        {
            if (Random.value > _dropExpPer) return 0;

            int offsetValue = 0;
            if (Random.value <= bonusDropPer) offsetValue += bonusDropCount;

            return defaultDropCount + offsetValue;
        }
        
        private void HandleUpgradeDropExpCount()
        {
            defaultDropCount++;
        }
        
        private void HandleUpdateBonusExpPercent()
        {
            bonusDropPer = bonusExpPercentUpgradeData.currentLevel * 0.1f;
        }
        
        private async void HandleDroughtEvent(DroughtDataSO evt)
        {
            SetDropExpPercent(evt.percent);
            await Awaitable.WaitForSecondsAsync(evt.duration);
            SetDropExpPercent(1);
        }
        
        private async void HandleSunnyEvent(SunnyDataSO evt)
        {
            defaultDropCount += evt.expIncreaseAmount;
            await Awaitable.WaitForSecondsAsync(evt.duration);
            defaultDropCount -= evt.expIncreaseAmount;
        }

        public void SetBonusDropCount(int count)
        {
            bonusDropCount = count;
        }

        public void SetDropExpPercent(float count)
        {
            _dropExpPer = count;
        }

        public void SetDropExpValue(int count)
        {
            if (_dropExpValue > count) return;

            _dropExpValue = count;
        }
    }
}
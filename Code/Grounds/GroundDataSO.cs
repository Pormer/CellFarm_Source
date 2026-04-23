using UnityEngine;

namespace Grounds
{
    [CreateAssetMenu(fileName = "GroundData", menuName = "SO/Ground/Data", order = 0)]
    public class GroundDataSO : ScriptableObject
    {
        public Color defaultColor;
        public Color emptyColor;

        public int defaultExpDropCount = 1;
        public float createTime = 3;
        public float CreateTime => Mathf.Clamp(createTime * createTimeOffsetPercent, 1, 5);
        public float createTimeOffsetPercent;
        public int maxCountOffset;
        public int maxPlantCount;
        public Color[] stackColors;
    }
}
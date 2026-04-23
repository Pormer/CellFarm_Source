using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using Work.HN.Code.Dependencies;

namespace Grounds
{
    public class GroundOutlineRenderer : MonoBehaviour
    {
        [SerializeField] private GroundDataSO groundData;
        [SerializeField] private OutlineItem outlineItem;
        [SerializeField] private List<OutlineItem> outlineItems;
        [SerializeField] private Vector2Int outLineSize;

        [SerializeField] private ContactFilter2D groundFilter;

        [Inject] private GroundManager _groundM;
        private Dictionary<Vector2Int, OutlineItem> _outlineDic;
        private Collider2D[] _colliders;

        private void Awake()
        {
            outlineItems = new List<OutlineItem>();
            _outlineDic = new Dictionary<Vector2Int, OutlineItem>();
            _colliders = new Collider2D[4];
        }

        private void LateUpdate()
        {
            Rendering();
        }

        public void Rendering()
        {
            foreach (var item in _outlineDic.ToList())
            {
                var grounds = GetNearGrounds(item.Key).ToList();

                if (grounds.Count(g => g == null) > 2)
                {
                    return; //임시
                }
                
                if (grounds.Count > 2)
                {
                    //대각선이다.
                    bool isCrossA = !grounds[0].IsEmpty && !grounds[3].IsEmpty;
                    bool isCrossB = !grounds[1].IsEmpty && !grounds[2].IsEmpty;
                    
                    if (isCrossA || isCrossB)
                    {
                        int colorIndex = 0;
                        int minCrossA =  Mathf.Min(grounds[0].Level, grounds[3].Level);
                        int minCrossB =  Mathf.Min(grounds[1].Level, grounds[2].Level);
                        
                        Ground target;
                        Ground targetA = grounds[0].Level > grounds[3].Level ? grounds[3] : grounds[0];
                        Ground targetB = grounds[1].Level > grounds[2].Level ? grounds[2] : grounds[1];
                        
                        if (isCrossA && isCrossB)
                        {
                            colorIndex = Mathf.Min(minCrossA, minCrossB);
                            target = minCrossA == colorIndex ? targetA : targetB;
                        }
                        else
                        {
                            colorIndex = isCrossA ? minCrossA : minCrossB;
                            target = isCrossA ? targetA : targetB;
                        }
                        
                        Color color = target.IsMaxStack
                            ? groundData.defaultColor
                            : groundData.stackColors[colorIndex];
                        
                        item.Value.SetAllLine(color);
                    }
                    else
                    {
                        var nonEmptyList = grounds.Where(g => !g.IsEmpty).ToList();

                        if (nonEmptyList.Count <= 1)
                        {
                            item.Value.SetAllLine(groundData.emptyColor);
                        }
                        else
                        {
                            var emptyList = grounds.Where(g => g.IsEmpty).ToList();
                            var lowLevelGround = nonEmptyList.OrderBy(g => g.Level).First();
                            int colorIndex = lowLevelGround.Level;
                            
                            foreach (var empty in emptyList)
                            {
                                int idx = grounds.IndexOf(empty);
                                
                                item.Value.SetLine(idx, groundData.emptyColor);
                            }
                            
                            foreach (var nonEmpty in nonEmptyList)
                            {
                                int idx = grounds.IndexOf(nonEmpty);

                                Color color = nonEmpty.IsMaxStack
                                    ? groundData.defaultColor
                                    : groundData.stackColors[colorIndex];
                                item.Value.SetLine(idx, color);
                            }
                        }
                    }
                }
                else
                {
                    item.Value.SetAllLine(false);

                    if (grounds.Count > 1)
                    {
                        var firstGround = grounds[0];
                        var secondGround = grounds[1];
                        
                        Ground target = firstGround.Level > secondGround.Level ? secondGround : firstGround;
                        Color color = target.IsMaxStack
                            ? groundData.defaultColor
                            : groundData.stackColors[target.Level];
                        
                        for (int i = 0; i < grounds.Count; i++)
                        {
                            item.Value.SetLine(grounds[i].transform.position, color);
                        }
                    }
                }
            }
        }

        private Ground[] GetNearGrounds(Vector2Int center)
        {
            int cnt = Physics2D.OverlapCircle(center - new Vector2(0.5f, 0.5f), 0.5f, groundFilter, _colliders);
            
            var orderColList = _colliders.ToList().Take(cnt).OrderByDescending(c => c.transform.position.y)
                .ThenByDescending(c => c.transform.position.x).Select(c => c.GetComponent<Ground>());
            
            return orderColList.ToArray();
        }

        public void HandleBuildOutline()
        {
            outLineSize = _groundM.LandSize + Vector2Int.one;
            
            int minX = -outLineSize.x / 2;
            int maxX = outLineSize.x / 2;
            int minY = -outLineSize.y / 2;
            int maxY = outLineSize.y / 2;

            BuildOutline(minY, maxY, minX, maxX);
        }
        
        private void BuildOutline(int minY, int maxY, int minX, int maxX)
        {
            for (int y = minY + 1; y <= maxY; y++)
            {
                for (int x = minX + 1; x <= maxX; x++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (_outlineDic.ContainsKey(pos)) continue;

                    var item = Instantiate(outlineItem, transform);

                    Vector3 worldPos = (Vector2)pos;
                    item.transform.localPosition = worldPos;

                    _outlineDic.Add(pos, item);
                }
            }
        }

        #if UNITY_EDITOR
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            if (_outlineDic == null) return;
            
            foreach (var item in _outlineDic.ToList())
            {
                Gizmos.DrawWireSphere((Vector2)item.Key - new Vector2(0.5f, 0.5f), 0.5f);
            }
            
        }
        #endif
    }
}
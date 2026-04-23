using System.Linq;
using UnityEngine;

namespace Grounds
{
    public class OutlineItem : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] spriters;
        
        public void SetLine(int idx, Color color)
        {
            spriters[idx].gameObject.SetActive(true);
            spriters[idx].color = color;
        }
        
        public void SetAllLine(Color color)
        {
            foreach (var item in spriters)
            {
                item.gameObject.SetActive(true);
                item.color = color;
            }
        }

        public void SetLine(Vector3 pos, Color color, bool isActive = true)
        {
            float minDis = float.MaxValue;
            SpriteRenderer spriter = null;
            foreach (var item in spriters)
            {
                float distance = Vector2.Distance(item.transform.position, pos);

                if (distance < minDis)
                {
                    minDis = distance;
                    spriter = item;
                }
            }
            spriter.gameObject.SetActive(isActive);
            spriter.color = color;
        }

        public void SetLine(int idx, bool isActive)
        {
            spriters[idx].gameObject.SetActive(isActive);
        }
        
        public void SetAllLine(bool isActive)
        {
            foreach (var item in spriters)
            {
                item.gameObject.SetActive(isActive);
            }
        }
    }
}
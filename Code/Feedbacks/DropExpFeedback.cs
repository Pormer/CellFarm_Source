using Core.LevelSystem;
using Grounds;
using UnityEngine;

namespace Work.JW.Code.Feedbacks
{
    public class DropExpFeedback : Feedback
    {
        [SerializeField] private ExpItem item;
        [SerializeField] private Transform spawnTrm;

        public override void CreateFeedback()
        {
            int count = LevelManager.Instance.RandomDropExpCount();

            for (int i = 0; i < count; i++)
            {
                float xPos = Random.Range(-0.2f, 0.2f);
                float yPos = Random.Range(-0.2f, 0.2f);
                
                var exp = Instantiate(item);
                exp.transform.position = spawnTrm.position + new Vector3(xPos, yPos, 0f);
                exp.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
                
                exp.InitItem(1);
            }
        }

        public override void StopFeedback()
        {
            
        }
    }
}
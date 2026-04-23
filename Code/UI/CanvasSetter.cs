using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CanvasSetter : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;

        private void Awake()
        {
            var rectTrm = _canvas.GetComponent<RectTransform>();

            float widthRatio = rectTrm.rect.width / Screen.width;
            float heightRatio = rectTrm.rect.height / Screen.height;

            float offsetTop = (Screen.safeArea.yMax - Screen.height) * heightRatio;
            float offsetBottom = Screen.safeArea.yMin * heightRatio;
            float offsetLeft = Screen.safeArea.xMin * widthRatio;
            float offsetRight = (Screen.safeArea.xMax - Screen.width) * widthRatio;

            rectTrm.offsetMax = new Vector2(offsetRight, offsetTop);
            rectTrm.offsetMin = new Vector2(offsetLeft, offsetBottom);


            CanvasScaler scaler = _canvas.GetComponent<CanvasScaler>();
            Vector2 resolution = new Vector2(scaler.referenceResolution.x,
                scaler.referenceResolution.y + Mathf.Abs(offsetTop + Mathf.Abs(offsetBottom)));

            scaler.referenceResolution = resolution;
        }
    }
}
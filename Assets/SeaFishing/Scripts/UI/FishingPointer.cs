using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeaFishing
{
    public sealed class FishingPointer : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public Action<PointerEventData> Pressed;
        public Action<PointerEventData> Released;
        public Action<PointerEventData> Dragged;

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                Pressed?.Invoke(data);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                Released?.Invoke(data);
        }

        public void OnDrag(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                Dragged?.Invoke(data);
        }
    }
}

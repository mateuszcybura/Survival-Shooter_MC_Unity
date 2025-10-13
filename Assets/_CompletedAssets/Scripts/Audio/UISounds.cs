using UnityEngine;
using UnityEngine.EventSystems;
using FMODUnity;

namespace CompleteProject
{
    public class UISounds : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [EventRef]
        public string hoverSound;

        [EventRef]
        public string clickSound;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!string.IsNullOrEmpty(hoverSound))
                RuntimeManager.PlayOneShot(hoverSound);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!string.IsNullOrEmpty(clickSound))
                RuntimeManager.PlayOneShot(clickSound);
        }
    }
}

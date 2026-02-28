using UnityEngine;
using UnityEngine.EventSystems;

public class JumpButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private PlayerMovement player;

    public void OnPointerDown(PointerEventData eventData)
    {
        player.JumpButtonDown();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        player.JumpButtonUp();
    }
}
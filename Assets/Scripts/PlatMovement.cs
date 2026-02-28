using UnityEngine;

public class PlatMovement : MonoBehaviour
{
    [SerializeField] Vector3 startPosition;
    [SerializeField] Vector3 endPosition;

    void FixedUpdate()
    {
        float speed = GameSpeedController.Instance.currentSpeed;

        transform.position = new Vector3(
            transform.position.x - speed * Time.fixedDeltaTime,
            transform.position.y,
            transform.position.z
        );

        if (transform.position.x - endPosition.x <= speed * Time.fixedDeltaTime)
        {
            transform.position = startPosition;
        }
    }
}
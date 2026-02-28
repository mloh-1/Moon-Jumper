using UnityEngine;

public class RockMovement : MonoBehaviour
{
    [SerializeField] float destroyX = -20f;

    void FixedUpdate()
    {
        float speed = GameSpeedController.Instance.currentSpeed;

        transform.position = new Vector3(
            transform.position.x - speed * Time.fixedDeltaTime,
            transform.position.y,
            transform.position.z
        );

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

   
}

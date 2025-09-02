using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("isCollision");
        Player.instance.OnHandller(GetComponent<PolygonCollider2D>(), other);
    }
}
using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform player;
    public float minY = 0f;
    public float smoothSpeed = 5f;

    public static bool freezeCamera = false;

    void LateUpdate()
    {
        if (player == null) return;
        if (freezeCamera) return;
        
        Vector3 targetPos = new Vector3(
            player.position.x,
            Mathf.Max(player.position.y, minY),
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            smoothSpeed * Time.deltaTime
        );
    }
}
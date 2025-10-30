using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 0, -10);

    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}

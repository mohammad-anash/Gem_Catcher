using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField]
    private Transform Player;

    [SerializeField]
    private Vector3 OrignalPos = new Vector3(0f, 18.9f, -16f);

    void LateUpdate()
    {
        Vector3 pos = Player.position + OrignalPos;

        if (pos.z <= -19)
        {
            pos.z = -19;
        }

        transform.position = pos;
    }

}

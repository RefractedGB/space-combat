using Unity.Mathematics;
using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private GameObject moveTarget;

    void Update()
    {
        //Move the camera behind the player
        gameObject.transform.position = moveTarget.transform.position;
        gameObject.transform.rotation = moveTarget.transform.rotation;
    }
}

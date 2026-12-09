using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    Transform[] transformArray = null;

private void Awake()
    {
        transformArray = GetComponentsInChildren<Transform>();
        for (int i = 0; i < transformArray.Length; ++i)
        {
            
        }
    }

    private void Update()
    {
        FollowMouse();
    }

    void FollowMouse()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        Vector3 rotation = transformArray[1].transform.localEulerAngles;
        rotation.y += mouseX;
        rotation.x -= mouseY;
        transformArray[1].localEulerAngles = rotation;
    }
}

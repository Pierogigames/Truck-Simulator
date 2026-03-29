using UnityEngine;

public class worldUiOnTop : MonoBehaviour
{
    private Camera currentCam;

    void LateUpdate()
    {
        // znajdŸ aktywn¹ kamerê
        foreach (Camera cam in Camera.allCameras)
        {
            if (cam.isActiveAndEnabled && cam.CompareTag("MainCamera"))
            {
                currentCam = cam;
                break;
            }
        }

        if (currentCam == null) return;

        transform.position = currentCam.transform.position;
        transform.rotation = currentCam.transform.rotation;
    }
}

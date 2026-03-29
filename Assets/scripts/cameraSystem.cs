using UnityEngine;

public class cameraSystem : MonoBehaviour
{
    [SerializeField] private Camera[] cameras;
    [SerializeField] private float sensitivity;

    private int currentCam = 0;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.C))
            ChangeCamera();



    }
    void ChangeCamera()
    {
            cameras[currentCam].enabled = false;
            currentCam += 1;
            if (currentCam > 5)
                currentCam = 0;

            cameras[currentCam].enabled = true;
    }



}

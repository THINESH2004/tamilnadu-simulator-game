using UnityEngine;

public enum CameraMode {
    Interior,
    ThirdPerson,
    DroneCinematic,
    PassengerCabin
}

public class GameCameraManager : MonoBehaviour {
    [Header("Camera References")]
    public Camera mainCam;
    public Transform targetVehicle;
    
    [Header("Camera Mount Points")]
    public Transform interiorMount;
    public Transform thirdPersonMount;
    public Transform passengerMount;
    
    [Header("Settings")]
    public float thirdPersonSmoothSpeed = 10f;
    public float droneHeight = 20f;
    public float droneDistance = -30f;
    public CameraMode currentMode = CameraMode.ThirdPerson;

    private void Start() {
        if(mainCam == null) mainCam = Camera.main;
        SwitchMode(currentMode);
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.V)) {
            // Cycle through modes
            int nextMode = ((int)currentMode + 1) % 4;
            SwitchMode((CameraMode)nextMode);
        }
    }

    public void SwitchMode(CameraMode newMode) {
        currentMode = newMode;
        Debug.Log("Switched Camera to " + currentMode.ToString());
    }

    private void LateUpdate() {
        if(targetVehicle == null) return;

        switch(currentMode) {
            case CameraMode.Interior:
                mainCam.transform.position = interiorMount.position;
                mainCam.transform.rotation = interiorMount.rotation;
                
                // Allow looking around in interior
                float mouseX = Input.GetAxis("Mouse X");
                mainCam.transform.Rotate(0, mouseX * 2f, 0);
                break;
                
            case CameraMode.ThirdPerson:
                Vector3 desiredPos = targetVehicle.position + targetVehicle.TransformDirection(thirdPersonMount.localPosition);
                mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, desiredPos, Time.deltaTime * thirdPersonSmoothSpeed);
                mainCam.transform.LookAt(targetVehicle.position + Vector3.up * 2f);
                break;
                
            case CameraMode.DroneCinematic:
                Vector3 dronePos = targetVehicle.position + new Vector3(droneDistance, droneHeight, droneDistance);
                mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, dronePos, Time.deltaTime * 5f);
                mainCam.transform.LookAt(targetVehicle);
                break;
                
            case CameraMode.PassengerCabin:
                if(passengerMount != null) {
                    mainCam.transform.position = passengerMount.position;
                    mainCam.transform.rotation = passengerMount.rotation;
                } else {
                    SwitchMode(CameraMode.ThirdPerson); // Fallback if not a bus
                }
                break;
        }
    }
}

using UnityEngine;

public class BikeTrafficController : MonoBehaviour
{
    [Header("Bike Setup (Royal Enfield, Pulsar)")]
    public RealisticVehiclePhysics physics;
    public Transform handleBars;
    public Transform riderModel;
    
    [Header("Helmet Camera Mechanics")]
    public Camera mainCamera;
    public Transform helmetMount; // Placed exactly where the rider's eyes are
    private bool isHelmetCamActive = false;
    public Material helmetVisorOverlay; // UI Overlay for realistic borders

    [Header("Leaning Mechanics")]
    public float maxLeanAngle = 45f;
    public float leanSpeed = 5f;
    public Transform leaningPivot; // The root visual mesh of the bike (ignores wheel colliders)

    void Start()
    {
        if (physics == null) physics = GetComponent<RealisticVehiclePhysics>();
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        HandleLeaning();
        HandleFirstPersonToggle();
        HandleHeadBobbing();
    }

    private void HandleLeaning()
    {
        if (leaningPivot == null || physics == null) return;

        // Bikes lean into the turn based on speed and steering input
        float steeringInput = Input.GetAxis("Horizontal");
        
        // Only lean if moving fast enough
        float leanAmount = 0f;
        if (physics.currentSpeed > 10f)
        {
            leanAmount = -steeringInput * maxLeanAngle * (physics.currentSpeed / physics.topSpeed);
        }

        // Smoothly rotate the visual body of the bike, while colliders remain upright
        Quaternion targetRotation = Quaternion.Euler(0, 0, leanAmount);
        leaningPivot.localRotation = Quaternion.Lerp(leaningPivot.localRotation, targetRotation, Time.deltaTime * leanSpeed);
        
        // Also turn handlebars visually
        if (handleBars != null)
        {
            handleBars.localRotation = Quaternion.Euler(0, steeringInput * 30f, 0);
        }
    }

    private void HandleFirstPersonToggle()
    {
        // Press 'C' to toggle Helmet Camera
        if (Input.GetKeyDown(KeyCode.C) && helmetMount != null)
        {
            isHelmetCamActive = !isHelmetCamActive;
            
            GameCameraManager globalCam = FindObjectOfType<GameCameraManager>();
            if (globalCam != null)
            {
                // Disable global cam tracking temporarily
                globalCam.enabled = !isHelmetCamActive;
            }

            if (isHelmetCamActive)
            {
                // Snap camera to helmet
                mainCamera.transform.SetParent(helmetMount);
                mainCamera.transform.localPosition = Vector3.zero;
                mainCamera.transform.localRotation = Quaternion.identity;

                // Optionally hide the rider's head model so it doesn't clip the camera
                if (riderModel != null) riderModel.gameObject.SetActive(false);
            }
            else
            {
                // Unparent and return to third person
                mainCamera.transform.SetParent(null);
                if (globalCam != null) globalCam.enabled = true;
                if (riderModel != null) riderModel.gameObject.SetActive(true);
            }
        }
    }

    private void HandleHeadBobbing()
    {
        // In helmet cam mode, bob the camera slightly based on uneven road surfaces (suspension compression)
        if (isHelmetCamActive && physics != null && physics.currentSpeed > 5f)
        {
            float bob = Mathf.Sin(Time.time * physics.currentSpeed * 0.5f) * 0.05f;
            helmetMount.localPosition = new Vector3(0, bob, 0);
            
            // Allow rider to look around with mouse
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            helmetMount.Rotate(-mouseY * 2f, mouseX * 2f, 0);
            
            // Limit neck rotation
            Vector3 euler = helmetMount.localEulerAngles;
            if (euler.x > 180) euler.x -= 360;
            if (euler.y > 180) euler.y -= 360;
            euler.x = Mathf.Clamp(euler.x, -45f, 45f);
            euler.y = Mathf.Clamp(euler.y, -70f, 70f);
            euler.z = 0;
            helmetMount.localEulerAngles = euler;
        }
    }
}

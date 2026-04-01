using UnityEngine;

[System.Serializable]
public class AxleInfo {
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor;
    public bool steering;
}

public class RealisticVehiclePhysics : MonoBehaviour {
    [Header("Engine & Performance")]
    public float maxMotorTorque = 4000f;
    public float maxSteeringAngle = 30f;
    public float currentSpeed;
    public float topSpeed = 120f;
    public float brakeForce = 15000f;
    
    [Header("Axle Setup")]
    public System.Collections.Generic.List<AxleInfo> axleInfos;
    
    [Header("Vehicle Dynamics")]
    [Tooltip("Affects handling and suspension heavily")]
    public float loadWeight = 0f;
    public float baseMass = 3000f; // E.g. Tipper truck baseline
    
    [Header("Systems")]
    public float fuelLevel = 100f;
    public float engineTemperature = 90f; // Celsius
    
    private Rigidbody rb;

    public void Start() {
        rb = GetComponent<Rigidbody>();
        UpdateWeight();
    }

    public void UpdateWeight() {
        if(rb != null) {
            rb.mass = baseMass + loadWeight;
            // Lower center of mass for stability
            rb.centerOfMass = new Vector3(0, -0.5f, 0); 
        }
    }

    public void FixedUpdate() {
        float motor = maxMotorTorque * Input.GetAxis("Vertical");
        float steering = maxSteeringAngle * Input.GetAxis("Horizontal");
        bool applyBrake = Input.GetKey(KeyCode.Space);

        currentSpeed = rb.velocity.magnitude * 3.6f; // km/h
        
        // Fuel & Temp simulation
        if (Mathf.Abs(motor) > 0) {
            fuelLevel -= 0.01f * Time.deltaTime * (1 + (loadWeight/baseMass));
            engineTemperature += 0.05f * Time.deltaTime * (1 + (loadWeight/baseMass));
            if (engineTemperature > 120f) {
                Debug.LogWarning("Engine Overheating!");
                motor = 0; // Throttle cut off
            }
        } else {
            engineTemperature = Mathf.Max(90f, engineTemperature - 0.1f * Time.deltaTime);
        }

        foreach (AxleInfo axleInfo in axleInfos) {
            if (axleInfo.steering) {
                axleInfo.leftWheel.steerAngle = steering;
                axleInfo.rightWheel.steerAngle = steering;
            }
            if (axleInfo.motor) {
                if (currentSpeed < topSpeed) {
                    axleInfo.leftWheel.motorTorque = motor;
                    axleInfo.rightWheel.motorTorque = motor;
                } else {
                    axleInfo.leftWheel.motorTorque = 0;
                    axleInfo.rightWheel.motorTorque = 0;
                }
            }

            if (applyBrake) {
                axleInfo.leftWheel.brakeTorque = brakeForce;
                axleInfo.rightWheel.brakeTorque = brakeForce;
            } else {
                axleInfo.leftWheel.brakeTorque = 0;
                axleInfo.rightWheel.brakeTorque = 0;
            }

            ApplyLocalPositionToVisuals(axleInfo.leftWheel);
            ApplyLocalPositionToVisuals(axleInfo.rightWheel);
        }
    }

    public void ApplyLocalPositionToVisuals(WheelCollider collider) {
        if (collider.transform.childCount == 0) {
            return;
        }

        Transform visualWheel = collider.transform.GetChild(0);

        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        visualWheel.transform.position = position;
        visualWheel.transform.rotation = rotation;
    }
}

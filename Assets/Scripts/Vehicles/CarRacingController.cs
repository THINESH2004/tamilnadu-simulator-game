using UnityEngine;

public class CarRacingController : MonoBehaviour
{
    [Header("Car Setup (Thar, Safari, Swift)")]
    public RealisticVehiclePhysics physics;
    public ParticleSystem nitrousFlames;
    public TrailRenderer[] tireSkidMarks;
    
    [Header("Racing Mechanics")]
    public float nitroBoostPower = 2000f;
    public float nitroCapacity = 100f;
    public float driftFrictionMultiplier = 0.4f; // Reduces grip for drifting

    private bool isDrifting = false;
    private WheelFrictionCurve[] baseSidewaysFriction;

    void Start()
    {
        if (physics == null) physics = GetComponent<RealisticVehiclePhysics>();

        // Store original wheel friction from physics script
        if (physics != null && physics.axleInfos.Count > 0)
        {
            baseSidewaysFriction = new WheelFrictionCurve[physics.axleInfos.Count * 2];
            for (int i = 0; i < physics.axleInfos.Count; i++)
            {
                baseSidewaysFriction[i * 2] = physics.axleInfos[i].leftWheel.sidewaysFriction;
                baseSidewaysFriction[i * 2 + 1] = physics.axleInfos[i].rightWheel.sidewaysFriction;
            }
        }
    }

    void Update()
    {
        HandleNitrous();
        HandleDrifting();
    }

    private void HandleNitrous()
    {
        // Press Shift to use Nitro Boost on highways
        if (Input.GetKey(KeyCode.LeftShift) && nitroCapacity > 0)
        {
            nitroCapacity -= Time.deltaTime * 20f; // Drain nitro fast

            if (physics != null && physics.currentSpeed < physics.topSpeed * 1.5f)
            {
                foreach (var axle in physics.axleInfos)
                {
                    if (axle.motor)
                    {
                        axle.leftWheel.motorTorque += nitroBoostPower;
                        axle.rightWheel.motorTorque += nitroBoostPower;
                    }
                }
            }

            if (nitrousFlames != null && !nitrousFlames.isPlaying) nitrousFlames.Play();
        }
        else
        {
            if (nitrousFlames != null && nitrousFlames.isPlaying) nitrousFlames.Stop();
        }
    }

    private void HandleDrifting()
    {
        // Spacebar is usually Handbrake. If turning sharply at high speed, trigger drift.
        bool handbrake = Input.GetKey(KeyCode.Space);
        float steering = Input.GetAxis("Horizontal");

        if (handbrake && Mathf.Abs(steering) > 0.5f && physics.currentSpeed > 40f)
        {
            if (!isDrifting)
            {
                StartDrift();
                isDrifting = true;
            }
        }
        else
        {
            if (isDrifting)
            {
                StopDrift();
                isDrifting = false;
            }
        }
    }

    private void StartDrift()
    {
        if (physics == null) return;
        
        // Lower sideways friction (stiffness) on rear wheels to allow sliding
        for (int i = 0; i < physics.axleInfos.Count; i++)
        {
            if (!physics.axleInfos[i].steering) // Usually rear wheels
            {
                WheelFrictionCurve newFrictionLR = physics.axleInfos[i].leftWheel.sidewaysFriction;
                newFrictionLR.stiffness *= driftFrictionMultiplier;
                physics.axleInfos[i].leftWheel.sidewaysFriction = newFrictionLR;

                WheelFrictionCurve newFrictionRR = physics.axleInfos[i].rightWheel.sidewaysFriction;
                newFrictionRR.stiffness *= driftFrictionMultiplier;
                physics.axleInfos[i].rightWheel.sidewaysFriction = newFrictionRR;
            }
        }

        // Enable Skidmarks
        foreach(var skid in tireSkidMarks)
        {
            skid.emitting = true;
        }
    }

    private void StopDrift()
    {
        if (physics == null || baseSidewaysFriction == null) return;

        // Restore original friction
        for (int i = 0; i < physics.axleInfos.Count; i++)
        {
            if (!physics.axleInfos[i].steering)
            {
                physics.axleInfos[i].leftWheel.sidewaysFriction = baseSidewaysFriction[i * 2];
                physics.axleInfos[i].rightWheel.sidewaysFriction = baseSidewaysFriction[i * 2 + 1];
            }
        }

        // Disable Skidmarks
        foreach(var skid in tireSkidMarks)
        {
            skid.emitting = false;
        }
    }
}

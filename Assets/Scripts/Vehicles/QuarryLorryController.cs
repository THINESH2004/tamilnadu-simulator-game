using UnityEngine;

public class QuarryLorryController : MonoBehaviour
{
    [Header("Lorry Setup (Ashok Leyland/Tata)")]
    public RealisticVehiclePhysics physics;
    public Transform mainTipperBody;
    public ParticleSystem dustTrailParticles;
    public ParticleSystem exhaustSmokeParticles;

    [Header("Sand Load System")]
    public float currentSandLoad = 0f; // in KG
    public float maxSandCapacity = 10000f; // 10 Tons
    public GameObject sandVisualMesh; // Visual representation of sand in the tipper
    
    [Header("Off-Road Terrain Mechanics")]
    public LayerMask looseSoilLayer;
    public bool isOffRoading = false;
    private WheelFrictionCurve baseForwardFriction;
    private WheelFrictionCurve baseSidewayFriction;

    void Start()
    {
        if (physics == null) physics = GetComponent<RealisticVehiclePhysics>();

        // Store standard friction to reset when back on tarmac
        if (physics != null && physics.axleInfos.Count > 0)
        {
            baseForwardFriction = physics.axleInfos[0].leftWheel.forwardFriction;
            baseSidewayFriction = physics.axleInfos[0].leftWheel.sidewaysFriction;
        }
        UpdateSandVisuals();
    }

    void Update()
    {
        // Simulate Unloading action (Tipper Body Raise)
        if (Input.GetKey(KeyCode.U))
        {
            RaiseTipper();
        }
        else
        {
            LowerTipper();
        }

        CheckTerrain();
        HandleEffects();
    }

    private void CheckTerrain()
    {
        // Simple raycast down from wheels to check ground type
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f, looseSoilLayer))
        {
            if (!isOffRoading)
            {
                ApplyLooseSoilPhysics();
                isOffRoading = true;
            }
        }
        else
        {
            if (isOffRoading)
            {
                RestoreTarmacPhysics();
                isOffRoading = false;
            }
        }
    }

    private void ApplyLooseSoilPhysics()
    {
        // Lower friction to simulate slipping in mud/sand quarry
        if (physics == null) return;
        foreach (var axle in physics.axleInfos)
        {
            WheelFrictionCurve newForward = axle.leftWheel.forwardFriction;
            newForward.stiffness = 0.5f; // reduced grip
            axle.leftWheel.forwardFriction = newForward;
            axle.rightWheel.forwardFriction = newForward;
        }
    }

    private void RestoreTarmacPhysics()
    {
        if (physics == null) return;
        foreach (var axle in physics.axleInfos)
        {
            axle.leftWheel.forwardFriction = baseForwardFriction;
            axle.rightWheel.forwardFriction = baseForwardFriction;
            axle.leftWheel.sidewaysFriction = baseSidewayFriction;
            axle.rightWheel.sidewaysFriction = baseSidewayFriction;
        }
    }

    private void HandleEffects()
    {
        if (physics == null) return;
        
        // Heavy exhaust smoke if engine is under immense load (overweight)
        if (physics.engineTemperature > 105f || (physics.currentSpeed < 10 && Input.GetAxis("Vertical") > 0.8f))
        {
            if (exhaustSmokeParticles != null && !exhaustSmokeParticles.isPlaying) exhaustSmokeParticles.Play();
        }
        else
        {
            if (exhaustSmokeParticles != null && exhaustSmokeParticles.isPlaying) exhaustSmokeParticles.Stop();
        }

        // Dust trails when offroading in quarry
        if (isOffRoading && physics.currentSpeed > 5f)
        {
            if (dustTrailParticles != null && !dustTrailParticles.isPlaying) dustTrailParticles.Play();
        }
        else
        {
            if (dustTrailParticles != null && dustTrailParticles.isPlaying) dustTrailParticles.Stop();
        }
    }

    public void LoadSand(float amount)
    {
        currentSandLoad = Mathf.Clamp(currentSandLoad + amount, 0, maxSandCapacity);
        if (physics != null)
        {
            physics.loadWeight = currentSandLoad;
            physics.UpdateWeight();
        }
        UpdateSandVisuals();
    }

    private void RaiseTipper()
    {
        if (mainTipperBody == null) return;
        
        // Rotate body up
        float angle = Mathf.MoveTowardsAngle(mainTipperBody.localEulerAngles.x, -45f, Time.deltaTime * 10f);
        mainTipperBody.localEulerAngles = new Vector3(angle, 0, 0);

        // Gradually drop sand
        if (mainTipperBody.localEulerAngles.x < -20f)
        {
            currentSandLoad = Mathf.MoveTowards(currentSandLoad, 0, Time.deltaTime * 2000f);
            if (physics != null) physics.loadWeight = currentSandLoad;
            UpdateSandVisuals();
        }
    }

    private void LowerTipper()
    {
        if (mainTipperBody == null) return;
        float angle = Mathf.MoveTowardsAngle(mainTipperBody.localEulerAngles.x, 0, Time.deltaTime * 15f);
        mainTipperBody.localEulerAngles = new Vector3(angle, 0, 0);
    }

    private void UpdateSandVisuals()
    {
        if (sandVisualMesh != null)
        {
            float fillRatio = currentSandLoad / maxSandCapacity;
            sandVisualMesh.transform.localScale = new Vector3(1, fillRatio, 1);
            sandVisualMesh.SetActive(currentSandLoad > 0);
        }
    }
}

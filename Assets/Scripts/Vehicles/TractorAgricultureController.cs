using UnityEngine;

public class TractorAgricultureController : MonoBehaviour
{
    [Header("Tractor Setup")]
    public RealisticVehiclePhysics physics;
    public Transform ploughToolAttachment;
    public Transform steeringWheelVisual;
    public ParticleSystem soilDigParticles;

    [Header("Ploughing Mechanics")]
    public float ploughDepth = -0.5f; // How deep the attachment goes into the soil
    public bool isPloughing = false;
    public float baseTractorSpeedLimit = 35f; // Tractors are slow

    // In a full game, you might use a compute shader or voxel terrain to actually modify the ground.
    // Here we paint "tilled soil" textures to the terrain splatmap.

    void Start()
    {
        if (physics == null) physics = GetComponent<RealisticVehiclePhysics>();
        
        if (physics != null)
        {
            // Limit tractor top speed significantly compared to cars
            physics.topSpeed = baseTractorSpeedLimit;
        }
    }

    void Update()
    {
        HandleAttachments();
        SimulateVisuals();
    }

    private void HandleAttachments()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPloughing = !isPloughing;
            TogglePlough(isPloughing);
        }

        if (isPloughing && physics.currentSpeed > 2f)
        {
            // If the tool is engaged in the dirt, the engine load massively increases
            physics.loadWeight = 5000f; // Artificial drag weight
            physics.UpdateWeight();
            
            if (soilDigParticles != null && !soilDigParticles.isPlaying)
            {
                soilDigParticles.Play();
            }

            // Call function to modify terrain texture directly underneath the tool
            ModifyTerrainTextureUnderneath();
        }
        else
        {
            physics.loadWeight = 0f; // Reset normal drag
            physics.UpdateWeight();

            if (soilDigParticles != null && soilDigParticles.isPlaying)
            {
                soilDigParticles.Stop();
            }
        }
    }

    private void TogglePlough(bool state)
    {
        if (ploughToolAttachment == null) return;

        // Animate the back tractor arms lowering into the ground
        Vector3 targetPos = ploughToolAttachment.localPosition;
        if (state)
            targetPos.y = ploughDepth; // Lower into ground
        else
            targetPos.y = 0.5f; // Raise up safe

        // (In a real implementation, use a Lerp or Animation curve to smoothly raise/lower)
        ploughToolAttachment.localPosition = targetPos;
        Debug.Log("Plough state: " + (state ? "Engaged (Heavy Engine Load)" : "Raised"));
    }

    private void SimulateVisuals()
    {
        // Indian tractors often vibrate heavily at idle
        if (physics != null && physics.currentSpeed < 1f && Input.GetAxis("Vertical") == 0)
        {
            float shake = Mathf.Sin(Time.time * 50f) * 0.002f;
            transform.position += new Vector3(0, shake, 0);
        }

        // Steer the steering wheel visual to match driver input (Since most tractor setups are open cab)
        if (steeringWheelVisual != null)
        {
            float steeringInput = Input.GetAxis("Horizontal");
            steeringWheelVisual.localEulerAngles = new Vector3(0, 0, -steeringInput * 180f);
        }
    }

    private void ModifyTerrainTextureUnderneath()
    {
        // This is a placeholder for standard Unity Terrain Alphamap editing.
        // During actual gameplay, it gets the TerrainData at the `ploughToolAttachment.position`
        // and swaps the grass/dirt splatmap weight to a "tilled soil" texture layer.
        
        // E.g.: Terrain.activeTerrain.terrainData.SetAlphamaps(x, y, newAlphaMapArray);
    }
}

# Tamil Nadu Simulator - Unity Project Setup Guide

Welcome to the foundational codebase for the realistic Tamil Nadu Open-World Driving Simulator. Due to the massive scale of the requested game (Euro Truck Simulator quality graphics, multiple vehicle types, full traffic AI, and a large-scale open-world map of Tamil Nadu cities), the core logic has been provided as C# scripts to be integrated into the **Unity Game Engine (2022 LTS or newer)**.

## How to setup this project

1. **Create a new Unity Project:**
   - Open Unity Hub and create a new project.
   - Choose the "High Definition Render Pipeline (HDRP)" or "Universal Render Pipeline (URP)" template. (HDRP is highly recommended for ultra-realistic graphics, lighting, and reflections matching Euro Truck Simulators).

2. **Import the Scripts:**
   - Copy the `Assets` folder provided here into your new Unity project's root folder.

3. **Setting up the Vehicles:**
   - Import high-quality 3D models for TNSTC Buses, Ashok Leyland Lorries, Mahindra Thar, and Tractors.
   - Attach the **`RealisticVehiclePhysics.cs`** script to the root GameObject of your vehicle model.
   - Add a Rigidbody component, set the mass, and assign WheelColliders to the `Axle Setup` array in the script.
   - For buses, also attach the **`BusTransportController.cs`** script and configure passenger capacity and ticket fares.

4. **Camera Setup:**
   - Create an empty GameObject for the Player and attach the **`GameCameraManager.cs`** script.
   - Assign camera mount transforms (empty GameObjects nested inside the vehicle) for the interior dashboard view, roof-drone view, and passenger cabin.

5. **Environment and Weather:**
   - Create an empty GameObject in your scene named "Weather Manager".
   - Attach the **`TimeWeatherManager.cs`** script.
   - Assign a Directional Light to the SunLight property to enable the full day-night cycle.
   - Attach Particle Systems for Dust (Quarry mode) and Rain (Highway riding).

6. **Traffic AI:**
   - Bake a NavMesh on your terrain (Window > AI > Navigation).
   - Add the **`TrafficAI.cs`** script to the NPC vehicles (Share autos, bikes, other buses) and attach a NavMeshAgent component.
   - Define a path by placing empty GameObjects on the road and adding them to the `waypoints` array. 

## Next Steps for Development
*   **Map Design:** Download terrain heightmaps of Tamil Nadu from OpenStreetMap or Terrain.party to sculpt accurate hill station roads (Ooty/Kodaikanal) and ECR highways.
*   **Assets:** You will need to source or create Tamil-language road signs, local shop 3D models (petty shops), toll gates, and accurate Indian vehicle models.
*   **Check the GDD:** Review the `Tamil_Nadu_Simulator_GDD.md` document in your artifact directory for the full game design plan, phases, and vehicle-specific mechanics to implement next.

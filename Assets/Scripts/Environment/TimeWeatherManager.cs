using UnityEngine;

public enum WeatherState {
    Clear,
    Rain,
    Fog,
    DustStorm
}

public class TimeWeatherManager : MonoBehaviour {
    [Header("Day/Night Cycle")]
    public float timeMultiplier = 60f; // 1 real sec = 60 game secs
    [Range(0, 24)] public float currentTimeOfDay;
    public Light sunLight;
    public float sunInitialIntensity = 1f;

    [Header("Weather System")]
    public WeatherState currentWeather;
    public ParticleSystem rainSystem;
    public ParticleSystem dustSystem;
    
    [Header("Lighting Assets (Tamil Nadu Vibes)")]
    public Material skyboxMorning;
    public Material skyboxDay;
    public Material skyboxSunset;
    public Material skyboxNight;

    private void Start() {
        ChangeWeather(WeatherState.Clear);
    }

    private void Update() {
        UpdateDayNightCycle();

        if (Input.GetKeyDown(KeyCode.R)) {
            ChangeWeather(WeatherState.Rain);
        } else if (Input.GetKeyDown(KeyCode.T)) {
            ChangeWeather(WeatherState.DustStorm); // i.e. Sand Quarry Mode
        } else if (Input.GetKeyDown(KeyCode.Y)) {
            ChangeWeather(WeatherState.Fog); // Ooty/Kodaikanal Mode
        }
    }

    private void UpdateDayNightCycle() {
        currentTimeOfDay += (Time.deltaTime * timeMultiplier) / 86400f; // Seconds in a day

        if (currentTimeOfDay >= 1) {
            currentTimeOfDay = 0;
        }

        // Rotate sun (Assuming X axis rotation controls time of day)
        float sunAngle = currentTimeOfDay * 360f - 90f;
        sunLight.transform.localRotation = Quaternion.Euler(new Vector3(sunAngle, 0, 0));

        UpdateLightingEffects();
    }

    private void UpdateLightingEffects() {
        if (currentTimeOfDay <= 0.23f || currentTimeOfDay >= 0.75f) {
            sunLight.intensity = 0; // Night
            RenderSettings.ambientIntensity = 0.2f; // Streetlights needed
            // Toggle headlights on vehicles here
        } else if (currentTimeOfDay <= 0.25f) {
            sunLight.intensity = Mathf.Lerp(0, sunInitialIntensity, (currentTimeOfDay - 0.23f) / 0.02f); // Sunrise
            sunLight.color = new Color(1f, 0.6f, 0.3f); // Warm sunrise color
        } else if (currentTimeOfDay >= 0.73f) {
            sunLight.intensity = Mathf.Lerp(sunInitialIntensity, 0, (currentTimeOfDay - 0.73f) / 0.02f); // Sunset
            sunLight.color = new Color(0.9f, 0.4f, 0.2f); // Orange sunset
        } else {
            sunLight.intensity = sunInitialIntensity; // Day
            sunLight.color = Color.white;
            RenderSettings.ambientIntensity = 1f;
        }
    }

    public void ChangeWeather(WeatherState newState) {
        currentWeather = newState;
        
        switch (newState) {
            case WeatherState.Clear:
                if(rainSystem != null) rainSystem.Stop();
                if(dustSystem != null) dustSystem.Stop();
                RenderSettings.fog = false;
                break;
                
            case WeatherState.Rain:
                if(rainSystem != null) rainSystem.Play();
                if(dustSystem != null) dustSystem.Stop();
                RenderSettings.fog = true;
                RenderSettings.fogDensity = 0.01f;
                RenderSettings.fogColor = Color.gray;
                // Add wet road shader update here
                break;
                
            case WeatherState.Fog:
                if(rainSystem != null) rainSystem.Stop();
                if(dustSystem != null) dustSystem.Stop();
                RenderSettings.fog = true;
                RenderSettings.fogDensity = 0.08f;
                RenderSettings.fogColor = Color.white;
                break;

            case WeatherState.DustStorm:
                if(rainSystem != null) rainSystem.Stop();
                if(dustSystem != null) dustSystem.Play();
                RenderSettings.fog = true;
                RenderSettings.fogDensity = 0.05f;
                RenderSettings.fogColor = new Color(0.8f, 0.7f, 0.5f); // Brownish dust hue
                break;
        }
        Debug.Log("Weather changed to: " + newState.ToString());
    }
}

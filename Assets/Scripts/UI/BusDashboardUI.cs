using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BusDashboardUI : MonoBehaviour
{
    [Header("UI Text References")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI fuelText;
    public TextMeshProUGUI tempText;
    public TextMeshProUGUI passengerCountText;
    public TextMeshProUGUI incomeText;
    public TextMeshProUGUI doorStatusText;
    public TextMeshProUGUI nextStopText;
    public TextMeshProUGUI timeText;

    [Header("UI Visual Indicators")]
    public Image speedometerNeedle;
    public Image fuelGaugeBar;
    public Image tempGaugeBar;
    
    [Header("Script References")]
    public RealisticVehiclePhysics busPhysics;
    public BusTransportController busController;
    public TimeWeatherManager weatherManager;

    private float maxSpeedDial = 140f; // Max speed on the speedometer face

    void Start()
    {
        if (busPhysics == null) busPhysics = FindObjectOfType<RealisticVehiclePhysics>();
        if (busController == null) busController = FindObjectOfType<BusTransportController>();
        if (weatherManager == null) weatherManager = FindObjectOfType<TimeWeatherManager>();
    }

    void Update()
    {
        UpdateDrivingStats();
        UpdateBusOperations();
        UpdateEnvironment();
    }

    private void UpdateDrivingStats()
    {
        if (busPhysics != null)
        {
            // Update Speed Text
            float speedStr = Mathf.RoundToInt(Mathf.Abs(busPhysics.currentSpeed));
            if (speedText != null) speedText.text = $"{speedStr} km/h";

            // Rotate Speedometer Needle (assuming 0 to -180 degrees rotation)
            if (speedometerNeedle != null)
            {
                float speedRel = busPhysics.currentSpeed / maxSpeedDial;
                float angle = Mathf.Lerp(0, -180f, speedRel); // Adjust based on your UI dial design
                speedometerNeedle.transform.localEulerAngles = new Vector3(0, 0, angle);
            }

            // Update Fuel
            if (fuelGaugeBar != null) fuelGaugeBar.fillAmount = busPhysics.fuelLevel / 100f;
            if (fuelText != null) fuelText.text = $"Fuel: {Mathf.RoundToInt(busPhysics.fuelLevel)}%";

            // Update Engine Temp
            if (tempGaugeBar != null)
            {
                // Engine temp usually sits between 90C to 120C
                float tempRel = (busPhysics.engineTemperature - 80f) / 40f; 
                tempGaugeBar.fillAmount = Mathf.Clamp01(tempRel);
                if (tempGaugeBar.fillAmount > 0.8f) tempGaugeBar.color = Color.red;
                else tempGaugeBar.color = Color.green;
            }
            if (tempText != null) tempText.text = $"{Mathf.RoundToInt(busPhysics.engineTemperature)}°C";
        }
    }

    private void UpdateBusOperations()
    {
        if (busController != null)
        {
            // Passenger & Income Info
            if (passengerCountText != null) passengerCountText.text = $"Passengers: {busController.currentPassengers} / {busController.maxCapacity}";
            if (incomeText != null) incomeText.text = $"Ticket Collection: ₹{Mathf.RoundToInt(busController.currentIncome)}";
            
            // Door Status
            if (doorStatusText != null) 
            {
                if (busController.areDoorsOpen)
                {
                    doorStatusText.text = "Doors: OPEN (Boarding)";
                    doorStatusText.color = Color.yellow;
                }
                else
                {
                    doorStatusText.text = "Doors: CLOSED";
                    doorStatusText.color = Color.white;
                }
            }

            // Next Stop Info
            if (nextStopText != null && busController.routeStops != null && busController.routeStops.Count > 0)
            {
                // Note: Depending on your exact logic, you might want to fetch 'currentStopIndex' 
                // but for this UI script, we'll just indicate a route is active.
                nextStopText.text = $"Operating Route: {busController.busType}";
            }
        }
    }

    private void UpdateEnvironment()
    {
        if (weatherManager != null && timeText != null)
        {
            // Convert 0-24 hour float format to digital clock format
            float timeVal = weatherManager.currentTimeOfDay * 24f;
            int hours = Mathf.FloorToInt(timeVal);
            int minutes = Mathf.FloorToInt((timeVal - hours) * 60f);
            
            string amPm = "AM";
            if (hours >= 12)
            {
                amPm = "PM";
                if (hours > 12) hours -= 12;
            }
            if (hours == 0) hours = 12;

            timeText.text = $"{hours:00}:{minutes:00} {amPm}";
        }
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BusPassengerStop {
    public string stopName;
    public Transform stopLocation;
    public int waitingPassengers;
}

public class BusTransportController : MonoBehaviour {
    [Header("Bus Setup (TNSTC/SETC)")]
    public string busType = "TNSTC City Bus";
    public int maxCapacity = 55;
    public int currentPassengers = 0;
    
    [Header("Economy & Fares")]
    public float currentIncome = 0f;
    public float baseTicketFare = 15f; // Rsi
    
    [Header("Route Management")]
    public List<BusPassengerStop> routeStops;
    private int currentStopIndex = 0;
    
    [Header("Doors & Animation")]
    public Animator doorAnimator;
    public bool areDoorsOpen = false;

    private void Start() {
        Debug.Log($"Starting new route on {busType}");
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.O)) {
            ToggleDoors();
        }

        if (Input.GetKeyDown(KeyCode.E) && areDoorsOpen) {
            HandlePassengerBoarding();
        }
    }

    public void ToggleDoors() {
        areDoorsOpen = !areDoorsOpen;
        if(doorAnimator != null) {
            doorAnimator.SetBool("Open", areDoorsOpen);
        }
        Debug.Log("Doors Open: " + areDoorsOpen);
    }

    public void HandlePassengerBoarding() {
        if (routeStops.Count == 0 || currentStopIndex >= routeStops.Count) return;

        BusPassengerStop currentStop = routeStops[currentStopIndex];
        
        // Simulating passenger exchange
        int gettingOff = Random.Range(0, currentPassengers / 2);
        currentPassengers -= gettingOff;

        int boarding = Mathf.Min(currentStop.waitingPassengers, maxCapacity - currentPassengers);
        currentPassengers += boarding;
        
        float revenue = boarding * baseTicketFare;
        currentIncome += revenue;

        Debug.Log($"At stop {currentStop.stopName}: {gettingOff} passengers left, {boarding} boarded. Revenue: Rs.{revenue}");

        currentStopIndex++;
        if(currentStopIndex >= routeStops.Count) {
             Debug.Log("Route Complete! Total Income: Rs." + currentIncome);
        }
    }
}

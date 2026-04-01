using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class TrafficAI : MonoBehaviour {
    [Header("NavMesh AI")]
    public NavMeshAgent agent;
    public Transform[] waypoints;
    private int currentWaypointIndex;

    [Header("Traffic Rules Engine")]
    public float currentSpeed;
    public float speedLimit = 60f; // km/h
    public bool isSignalRed = false;
    public bool isWrongSideDriving = false;
    
    [Header("Vehicle Characteristics")]
    public string vehicleModel; // e.g. "Share Auto", "Tractor", "TNSTC Bus"
    public bool hasHelmet = false; // Only for bikes

    void Start() {
        if(agent == null) agent = GetComponent<NavMeshAgent>();
        if(waypoints.Length > 0) SetNextDestination();
    }

    void Update() {
        // AI Navigation Update
        if (!agent.pathPending && agent.remainingDistance < 2f) {
            SetNextDestination();
        }

        // Simulate traffic light stop condition
        if (isSignalRed) {
            agent.isStopped = true;
        } else {
            agent.isStopped = false;
        }

        CalculateFines();
    }

    void SetNextDestination() {
        if (waypoints.Length == 0) return;
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    void CalculateFines() {
        // Mock up - In actual game, this runs on the player's vehicle, but AI can trigger it too
        // For Player Penalty System
        if (currentSpeed > speedLimit) {
            TriggerFine("Speeding", 1000f); // Overspeeding fine in Rs
        }

        if (isWrongSideDriving) {
            TriggerFine("Wrong Side Driving", 500f);
        }

        if (vehicleModel == "Bike" && !hasHelmet) {
            TriggerFine("No Helmet", 100f);
        }

        if (isSignalRed && currentSpeed > 5f) {
            TriggerFine("Signal Jump", 500f);
        }
    }

    void TriggerFine(string reason, float amount) {
        // This would call a global GameManager or UI pop-up
        if(Random.Range(0, 500) == 1) // Simulate occasional police checking
            Debug.LogWarning($"Police Checking! Fine for {reason}: Rs.{amount}");
    }
}

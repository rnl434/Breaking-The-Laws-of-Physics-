using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

// Class for managing game logic, including joules and purchased items.
public class LogicManager : MonoBehaviour
{
    // Class variables
    [SerializeField] private float startingJoules;
    private float joules;
    private float currentSpeed;
    private float mass = 70f; // mass in kg
    private float antimatterMass = 0f; // mass of antimatter in kg
    private readonly Dictionary<string, int> purchasedItems = new Dictionary<string, int>();


    // Class references to other scripts
    private GameConstants constants;


    // Class Functions
    public float GetJoules()
    {
        return joules;
    }
    public float CalcSpeed(float joules, float speedOfLight, float mass, float antimatterMass)
    {
        // Calculate the speed using the relativistic energy. Outputs in m/s
        // Uses the relativistic energy equation: E = mc^2 / sqrt(1 - v^2/c^2)
        float speedfraction = constants.CalcLightSpeedFraction(joules, speedOfLight, mass, antimatterMass);
        currentSpeed = speedfraction * speedOfLight;
        Debug.Log($"Current speed: {currentSpeed}");
        return currentSpeed;
    }
    public void ChangeJoules(float amount)
    {
        joules += amount;
    }



    // Game Loop Functions
    private void Start()
    {
        constants = FindObjectOfType<GameConstants>();
        joules = Mathf.Max(0, startingJoules);
    }

}


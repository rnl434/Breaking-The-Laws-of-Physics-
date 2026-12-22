using System;
using UnityEngine;

public class GameConstants : MonoBehaviour
{

    // Constants
    public const int minimumJoules = 0;
    public const float speedOfLight = 299792458f; // in meters per second

    // General functions
    public float CalcLightSpeedFraction(float joules, float speedOfLight, float mass, float antimatterMass)
    {
        // Calculate the fraction of light from the 
        // relativistic energy equation: E = mc^2 / sqrt(1 - v^2/c^2)
        float actualMass = mass - antimatterMass; // Adjust mass for antimatter
        float mcc = actualMass * speedOfLight * speedOfLight; 

        float fractionOfLightSpeed = Mathf.Sqrt(1 - (mcc) / Mathf.Pow(joules + mcc, 0.5f));
        Debug.Log($"Fraction of light speed: {fractionOfLightSpeed}");
        // Gives the fraction between 0 and 1
        return fractionOfLightSpeed;
    }





}
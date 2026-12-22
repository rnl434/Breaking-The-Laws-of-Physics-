using System;
using UnityEngine;

public class GameConstants : MonoBehaviour
{

    // Constants
    public const int minimumJoules = 0;
    public const float speedOfLight = 299792458f; // in meters per second


    // General functions
    public float CalcLightSpeedFraction(float joules, float speedOfLight, float mass)
    {
        // Calculate the fraction of light speed based on joules, speed of light, and mass.
        float mcc = mass * speedOfLight * speedOfLight;        
        float fractionOfLightSpeed = Mathf.Sqrt(1 - (mcc) / Mathf.Pow(joules + mcc, 0.5f));
        Debug.Log($"Fraction of light speed: {fractionOfLightSpeed}");
        return fractionOfLightSpeed;
    }





}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    // Player Script determining the player state and interactions with the game logic.

    private LogicManager logicManager;
    private GameConstants constants;


    private float currentSpeed;
    private float mass = 70f; // Example mass in kg


    // Start is called before the first frame update
    void Start()
    {
        logicManager = FindObjectOfType<LogicManager>();
        float joules = logicManager.GetJoules();
        currentSpeed = joules / 1000f; // Example calculation for speed
    }

    float CalcSpeed()
    {
        float joules = logicManager.GetJoules();
        currentSpeed = Mathf.Sqrt(2 * joules / mass); 
        return currentSpeed;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

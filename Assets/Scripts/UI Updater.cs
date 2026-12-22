using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIUpdater : MonoBehaviour
{
    // Class for updating the UI elements
    // Includes:
        // - Joules display
        // - Purchased items display
        // - Enabling of new UI elements when new items are purchased

    private LogicManager logic;

    [SerializeField] 
    private TMPro.TextMeshProUGUI joulesText;

    // Start is called before the first frame update
    void Start()
    {
        // Find the LogicManager in the scene
        logic = FindObjectOfType<LogicManager>();
        if (logic == null)
        {
            Debug.LogError("LogicManager not found in the scene.");
        }


        // Apply the initial joules value to the UI
        UpdateJoulesDisplay();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateJoulesDisplay();
    }


    void UpdateJoulesDisplay()
    {
        if (logic != null)
        {
            Debug.Log($"Updating joules display. Current joules: {logic.GetJoules()}");
            joulesText.text = $"Joules: {logic.GetJoules()}";
        }
    }
}

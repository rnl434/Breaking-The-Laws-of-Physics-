using System.Collections.Generic;
using UnityEngine;

public class LogicManager : MonoBehaviour
{
    // Class for managing game logic, including joules and purchased items.

    [SerializeField] private int startingJoules;

    private int joules;
    private readonly Dictionary<string, int> purchasedItems = new Dictionary<string, int>();
    public int CurrentJoules
    {
        get { return joules; }
    }

    private void Awake()
    {
        joules = Mathf.Max(0, startingJoules);
    }

    public int GetJoules()
    {
        Debug.Log($"Current joules: {joules}");
        return joules;
    }

    public void AddJoules(int amount)
    {
        joules += amount;
        Debug.Log($"Added {amount} joules. New total: {joules}");
    }

}


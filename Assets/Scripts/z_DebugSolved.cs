using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class z_DebugSolved : MonoBehaviour
{
    public void LogSolved() 
    {
        Debug.Log($"WrongObject '{name}' has been solved.");
    }
}
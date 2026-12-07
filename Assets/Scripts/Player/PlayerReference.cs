using System;
using UnityEngine;

public class PlayerReference : MonoBehaviour
{
    public static PlayerReference Instance { get; private set; } = null;

    public static event Action EnemyDied;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Multiple player instances detected. Deleting new instance...");
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public static void InvokeEnemyDied()
    {
        // print($"Is EnemyDied null: {EnemyDied == null}");
        EnemyDied?.Invoke();
    }
}
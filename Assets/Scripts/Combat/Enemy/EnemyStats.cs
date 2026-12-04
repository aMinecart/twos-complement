using Unity.VisualScripting.FullSerializer;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Enemy Stats", fileName = "NewEnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Durability")]
    public float maxHealth = 50f; 

    [Header("Offense")]
    public float damage = 5f; 
    public float fireInterval = 1.5f; //seconds between shots
    public float attackRange = 15f; 

    [Header("Awareness & Movement")]
    public float detectionRange = 20f; 
    public float reactionTime = 1.0f; //delays before spotting the player 
    public float moveSpeed = 3f; 
}

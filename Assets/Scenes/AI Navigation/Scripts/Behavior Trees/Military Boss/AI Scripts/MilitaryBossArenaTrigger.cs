using UnityEngine;

// Activates arena and boss when player enters
[RequireComponent(typeof(SphereCollider))]
public class MilitaryBossArenaTrigger : MonoBehaviour
{
    [Header("Arena References")]
    [SerializeField] private GameObject arenaWalls;
    [SerializeField] private GameObject arenaColliders;
    [SerializeField] private GameObject boss;

    private bool encounterStarted;

    private void OnTriggerEnter(Collider other)
    {
        if (encounterStarted)
            return;

        if (!other.CompareTag("Player") &&
            other.GetComponentInParent<PlayerReference>() == null)
            return;

        if (arenaWalls == null || arenaColliders == null || boss == null)
        {
            Debug.LogError("Military Boss arena references are missing.");
            return;
        }

        encounterStarted = true;

        // Close arena and start the fight
        arenaWalls.SetActive(true);
        arenaColliders.SetActive(true);
        boss.SetActive(true);

        // Prevent the encounter from starting again
        GetComponent<SphereCollider>().enabled = false;

        Debug.Log("Military Boss encounter started.");
    }
}
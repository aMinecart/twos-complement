using Unity.VisualScripting;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        gameObject.transform.LookAt(PlayerReference.Instance.transform.position);

        if(Vector3.Distance(PlayerReference.Instance.transform.position, transform.position) < 30) gameObject.SetActive(false);
    }
}

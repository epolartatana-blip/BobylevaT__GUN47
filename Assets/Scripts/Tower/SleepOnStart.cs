using UnityEngine;

public class SleepOnStart : MonoBehaviour
{
    private void Start()
    {
        if (TryGetComponent<Rigidbody>(out var rb))
        {
            rb.Sleep();
        }
    }
}

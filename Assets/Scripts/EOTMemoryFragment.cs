using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EOTMemoryFragment : MonoBehaviour
{
    [SerializeField] private string memoryId = "memory_01";
    [SerializeField] private GameObject visualRoot;

    private void Start()
    {
        if (EOTWorldMemory.Instance != null &&
            EOTWorldMemory.Instance.IsRecovered(memoryId))
        {
            gameObject.SetActive(false);
        }
    }

    public bool Collect()
    {
        if (EOTWorldMemory.Instance == null)
            return false;

        bool recovered = EOTWorldMemory.Instance.Recover(memoryId);
        if (recovered)
            gameObject.SetActive(false);

        return recovered;
    }
}

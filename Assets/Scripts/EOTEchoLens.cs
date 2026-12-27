using UnityEngine;

public class EOTEchoLens : MonoBehaviour
{
    [SerializeField, Min(1f)] private float scanRadius = 18f;
    [SerializeField, Range(1f, 100f)] private float scanCost = 25f;
    [SerializeField, Min(0f)] private float rechargePerSecond = 8f;
    [SerializeField, Range(0f, 100f)] private float energy = 100f;
    [SerializeField] private LayerMask memoryLayer;

    public float Energy => energy;

    private void Update()
    {
        energy = Mathf.Min(100f, energy + rechargePerSecond * Time.deltaTime);
    }

    public bool TryScan()
    {
        if (energy < scanCost)
            return false;

        energy -= scanCost;
        Collider[] hits = Physics.OverlapSphere(transform.position, scanRadius, memoryLayer);

        foreach (Collider hit in hits)
        {
            EOTMemoryFragment fragment = hit.GetComponentInParent<EOTMemoryFragment>();
            if (fragment != null)
                hit.gameObject.SendMessage("Reveal", SendMessageOptions.DontRequireReceiver);
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, scanRadius);
    }
}

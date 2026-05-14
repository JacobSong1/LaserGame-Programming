using UnityEngine;
using UnityEngine.Events;

public class Laser : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float laserDistance = 8f;

    [Header("Raycast")]
    [SerializeField] private LayerMask ignoreMask; 

    [Header("Optional")]
    [SerializeField] private UnityEvent OnHitTarget;

    private GameManager gameManager; 

    private RaycastHit rayHit;
    private Ray ray;

    private void Awake()
    {
        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>(); 
        if (lineRenderer == null)
        {
            Debug.LogError("Laser needs a LineRenderer on the same GameObject.");
            enabled = false;
            return;
        }

        lineRenderer.positionCount = 2;

        gameManager = FindFirstObjectByType<GameManager>(); 
        if (gameManager == null)
            Debug.LogError("No GameManager found in scene. LoseGame will not work.");
    }

    private void Update()
    {
        ray = new Ray(transform.position, transform.forward);

        int mask = ~ignoreMask; 
        bool hit = Physics.Raycast(ray, out rayHit, laserDistance, mask); 

        if (hit)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, rayHit.point);

            if (rayHit.collider.CompareTag("Player") || rayHit.collider.transform.root.CompareTag("Player"))
            {
                gameManager?.LoseGame();
                return;
            }

            if (rayHit.collider.TryGetComponent(out Target target))
            {
                target.Hit();
                OnHitTarget?.Invoke();
            }
        }
        else
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position + transform.forward * laserDistance);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * laserDistance);
    }
}
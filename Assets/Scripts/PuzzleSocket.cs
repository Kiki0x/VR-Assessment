using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(MeshRenderer))]
public class PuzzleSocket : MonoBehaviour, IResettable
{
    [SerializeField] private string correctTag;
    [SerializeField] private Material successMaterial;

    private Material defaultMaterial;
    private MeshRenderer meshRenderer;
    private bool isSolved = false;

    private void Awake()
    {
<<<<<<< HEAD
        defaultMaterial = GetComponent<MeshRenderer>().material;
=======
        meshRenderer = GetComponent<MeshRenderer>();
        defaultMaterial = meshRenderer.material;
>>>>>>> cb8a86e (Refactored codebase to implement SOLID principles, Event-Driven Architecture, and ScriptableObjects)
    }

    private void Start()
    {
        FindObjectOfType<GameManager>()?.RegisterResettable(this);
    }

    private void OnTriggerStay(Collider other)
    {
        if (isSolved) return;

        if (other.CompareTag(correctTag))
        {
            Grabbable grabbable = other.GetComponent<Grabbable>();

            // Ensure object is fully released before snapping
            if (grabbable != null && grabbable.SelectingPointsCount > 0) return;

<<<<<<< HEAD
            if (other.CompareTag(correctTag))
            {
                isSolved = true;

                Rigidbody rb = other.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true; 

                other.transform.position = transform.position;
                other.transform.rotation = transform.rotation;

                MonoBehaviour[] scripts = other.GetComponentsInChildren<MonoBehaviour>();
                foreach (MonoBehaviour s in scripts)
                {
                    if (s.GetType().Name == "Grabbable" || s.GetType().Name.Contains("Interactable"))
                    {
                        s.enabled = false;
                    }
                }

                GetComponent<MeshRenderer>().material = successMaterial;

                if (GameManager.Instance != null) GameManager.Instance.ObjectPlaced();
            }
        }
    }

    public void ResetSocket()
=======
            CompleteSocket(other.gameObject);
        }
    }

    private void CompleteSocket(GameObject piece)
    {
        isSolved = true;
        meshRenderer.material = successMaterial;

        Rigidbody rb = piece.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        piece.transform.SetPositionAndRotation(transform.position, transform.rotation);

        MonoBehaviour[] scripts = piece.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour s in scripts)
        {
            if (s.GetType().Name == "Grabbable" || s.GetType().Name.Contains("Interactable"))
            {
                s.enabled = false;
            }
        }

        // Inform the system via event bus
        GameEventManager.OnObjectPlaced?.Invoke();
    }

    public void ResetState()
>>>>>>> cb8a86e (Refactored codebase to implement SOLID principles, Event-Driven Architecture, and ScriptableObjects)
    {
        isSolved = false;
        meshRenderer.material = defaultMaterial;
    }
}

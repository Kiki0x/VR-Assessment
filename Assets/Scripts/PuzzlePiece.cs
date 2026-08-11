using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PuzzlePiece : MonoBehaviour, IResettable
{
    [SerializeField] private PuzzleSettingsSO settings;

    private Vector3 startPos;
    private Quaternion startRot;
    private Rigidbody rb;
    private MonoBehaviour[] interactableScripts;

    private void Awake()
    {
        // Cache heavy references strictly at initialization
        rb = GetComponent<Rigidbody>();
        interactableScripts = GetComponentsInChildren<MonoBehaviour>(true);
    }

    private void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;

        // Register to the manager safely
        FindObjectOfType<GameManager>()?.RegisterResettable(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(settings.floorTag))
        {
            ResetState();
        }
    }

    public void ResetState()
    {
        gameObject.SetActive(false);

        // More performant than assigning position and rotation separately
        transform.SetPositionAndRotation(startPos, startRot);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        foreach (MonoBehaviour s in interactableScripts)
        {
            if (s.GetType().Name == "Grabbable" || s.GetType().Name.Contains("Interactable"))
            {
                s.enabled = true;
            }
        }

        gameObject.SetActive(true);
    }
}
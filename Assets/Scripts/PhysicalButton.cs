using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class PhysicalButton : MonoBehaviour
{
    public UnityEvent onPoke;

    [SerializeField] private float cooldownDuration = 1.0f;
    private bool isCooldown = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isCooldown)
        {
<<<<<<< HEAD
            onPoke.Invoke(); 

            isCooldown = true;
            Invoke("ResetCooldown", 1.0f);
=======
            onPoke?.Invoke();
            StartCoroutine(CooldownRoutine());
>>>>>>> cb8a86e (Refactored codebase to implement SOLID principles, Event-Driven Architecture, and ScriptableObjects)
        }
    }

    private IEnumerator CooldownRoutine()
    {
        isCooldown = true;
        yield return new WaitForSeconds(cooldownDuration);
        isCooldown = false;
    }
}
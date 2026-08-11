using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private PuzzleSettingsSO puzzleSettings;

    private int objectsRemaining;
    private float timer;
    private bool isTaskActive;

    // Registration pool for loose coupling
    private readonly List<IResettable> resettables = new List<IResettable>();

    private void OnEnable()
    {
        GameEventManager.OnObjectPlaced += HandleObjectPlaced;
    }

    private void OnDisable()
    {
        GameEventManager.OnObjectPlaced -= HandleObjectPlaced;
    }

    private void Start()
    {
        StartTask();
    }

    private void Update()
    {
        if (isTaskActive)
        {
            timer += Time.deltaTime;
            GameEventManager.OnTimerUpdated?.Invoke(timer);
        }
    }

    public void RegisterResettable(IResettable resettable)
    {
        if (!resettables.Contains(resettable))
        {
            resettables.Add(resettable);
        }
    }

    private void StartTask()
    {
        objectsRemaining = puzzleSettings.totalObjectsToPlace;
        timer = 0f;
        isTaskActive = true;

        GameEventManager.OnObjectsRemainingChanged?.Invoke(objectsRemaining);
    }

    private void HandleObjectPlaced()
    {
        objectsRemaining--;
        GameEventManager.OnObjectsRemainingChanged?.Invoke(objectsRemaining);

        if (objectsRemaining <= 0)
        {
            isTaskActive = false;
            GameEventManager.OnTaskCompleted?.Invoke();
            Debug.Log("Task Completed!");
        }
    }

<<<<<<< HEAD
    void TaskCompleted()
    {
        isTaskActive = false;
        Debug.Log("GameManager confirms Task Completed!");
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartTask()
    {
        timer = 0f;
        UpdateTimerUI();

        objectsRemaining = 3;
        remainingText.text = "Objects Remaining: " + objectsRemaining.ToString();
        isTaskActive = true;

        AutoReturn[] puzzlePieces = FindObjectsOfType<AutoReturn>();
        foreach (AutoReturn piece in puzzlePieces)
=======
    public void RestartTask()
    {
        StartTask();

        foreach (IResettable resettable in resettables)
>>>>>>> cb8a86e (Refactored codebase to implement SOLID principles, Event-Driven Architecture, and ScriptableObjects)
        {
            resettable.ResetState();
        }

        Physics.SyncTransforms();
<<<<<<< HEAD
        PuzzleSocket[] allSockets = FindObjectsOfType<PuzzleSocket>();
        foreach (PuzzleSocket socket in allSockets)
        {
            socket.ResetSocket();
        }
=======
>>>>>>> cb8a86e (Refactored codebase to implement SOLID principles, Event-Driven Architecture, and ScriptableObjects)
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
using System;

public static class GameEventManager
{
    public static Action OnObjectPlaced;
    public static Action OnTaskCompleted;
    public static Action<int> OnObjectsRemainingChanged;
    public static Action<float> OnTimerUpdated;
}
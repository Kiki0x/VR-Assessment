using UnityEngine;

[CreateAssetMenu(fileName = "PuzzleSettings", menuName = "ScriptableObjects/PuzzleSettings")]
public class PuzzleSettingsSO : ScriptableObject
{
    [Tooltip("Total number of objects required to complete the puzzle.")]
    public int totalObjectsToPlace = 3;

    [Tooltip("Tag used for the floor boundary to trigger a reset.")]
    public string floorTag = "Floor";
}
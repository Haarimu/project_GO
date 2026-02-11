using UnityEngine;
using System.Collections.Generic;

public class SlotManager : MonoBehaviour
{
    public List<Transform> targetPoints = new List<Transform>();

    private int occupiedCount = 0;

    public void OnCharacterClick(UICharacterMover character)
    {
    
        if (occupiedCount >= targetPoints.Count)
        {
            Debug.Log("¸ðµç ÀÚ¸®°¡ ²Ë Ã¡½À´Ï´Ù!");
            return;
        }

        Transform nextTarget = targetPoints[occupiedCount];

        character.GoToTarget(nextTarget);

        occupiedCount++;
    }
}
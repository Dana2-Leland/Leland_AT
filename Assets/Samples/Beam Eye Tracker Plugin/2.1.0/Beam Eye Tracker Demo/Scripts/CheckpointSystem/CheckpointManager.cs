using System;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    private Vector3 bestCheckpointPos;

    public void enterCheckPoint(GameObject checkpoint) {
        if (bestCheckpointPos.y <= checkpoint.gameObject.transform.position.y) { 
            bestCheckpointPos = checkpoint.gameObject.transform.position;
            Debug.Log("best checkpoint " + checkpoint.transform.name);
        }
    }

    public Vector3 getBestCheckpointPosition() {
        return bestCheckpointPos;
    }
    
}

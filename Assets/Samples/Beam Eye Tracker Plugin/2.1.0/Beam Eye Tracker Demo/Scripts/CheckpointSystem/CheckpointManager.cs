using System;
using Unity.VisualScripting;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    private GameObject[] checkpoints;

    private int bestCheckpoint;
    private bool hasEntered = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");
        Debug.Log(checkpoints.Length);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enterCheckPoint(GameObject checkpoint) {
        int entryNum = Array.IndexOf(checkpoints, checkpoint);
        Debug.Log("entry num " + entryNum);
        if (bestCheckpoint >= entryNum || !hasEntered) { //lower checkpoints means they're further along. counterintuitive unity.  
            hasEntered = true;
            bestCheckpoint = entryNum;
            Debug.Log("best checkpoint " + bestCheckpoint);
        }
    }

    public Vector3 getBestCheckpointPosition() {
        if (!hasEntered) {
            return new Vector3(0f, 0f, 0f);
        }
        return checkpoints[bestCheckpoint].transform.position;
    }
    
}

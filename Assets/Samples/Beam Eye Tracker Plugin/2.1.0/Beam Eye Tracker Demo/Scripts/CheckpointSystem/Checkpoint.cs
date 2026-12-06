using Unity.VisualScripting;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    CheckpointManager checkpointManager;
    void Start()
    {
        checkpointManager = GameObject.Find("CheckpointManager").GetComponent<CheckpointManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collider)
    {
        checkpointManager.enterCheckPoint(this.gameObject);
        Debug.Log("checkpoint entered, position " + this.gameObject.transform.position);
    }
}

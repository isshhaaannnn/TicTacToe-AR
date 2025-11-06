using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

[RequireComponent(typeof(ARRaycastManager))]
public class ARPlacementController : MonoBehaviour
{
    [SerializeField] private GameObject ticTacToeBoardPrefab;
    private GameObject spawnedBoard;
    private ARRaycastManager arRaycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private bool boardPlaced = false;

    void Awake()
    {
        arRaycastManager = GetComponent<ARRaycastManager>();
        Debug.Log("ARPlacementController Initialized");
    }

    void Update()
    {
        // Check if screen is being touched
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        // Only place on touch begin
        if (touch.phase != TouchPhase.Began)
            return;

        Debug.Log("Touch detected at: " + touch.position);

        // If board already placed, ignore touches
        if (boardPlaced)
        {
            Debug.Log("Board already placed, ignoring touch");
            return;
        }

        // Perform raycast from touch position
        if (arRaycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("Raycast HIT! Number of hits: " + hits.Count);
            
            // Get the hit pose
            Pose hitPose = hits[0].pose;
            Debug.Log("Hit Pose Position: " + hitPose.position);

            if (spawnedBoard == null && ticTacToeBoardPrefab != null)
            {
                Debug.Log("Instantiating GameBoard prefab");
                
                // Instantiate the board at the hit position
                spawnedBoard = Instantiate(
                    ticTacToeBoardPrefab, 
                    hitPose.position, 
                    hitPose.rotation
                );
                
                boardPlaced = true;
                
                Debug.Log("Board Spawned Successfully!");
                Debug.Log("Board Name: " + spawnedBoard.name);
                Debug.Log("Board Position: " + spawnedBoard.transform.position);
                Debug.Log("Board Children: " + spawnedBoard.transform.childCount);
            }
            else
            {
                if (ticTacToeBoardPrefab == null)
                {
                    Debug.LogError("GameBoard Prefab is NOT assigned!");
                }
                if (spawnedBoard != null)
                {
                    Debug.Log("Board already spawned");
                }
            }
        }
        else
        {
            Debug.Log("Raycast MISSED - No plane detected at touch position");
        }
    }

    public void ResetBoard()
    {
        Debug.Log("ResetBoard called");
        
        if (spawnedBoard != null)
        {
            Destroy(spawnedBoard);
            spawnedBoard = null;
            boardPlaced = false;
            Debug.Log("Board Destroyed and Reset");
        }
    }
}

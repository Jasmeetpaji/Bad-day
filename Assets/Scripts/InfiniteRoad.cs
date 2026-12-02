using UnityEngine;
using System.Collections.Generic;
public class InfiniteRoad : MonoBehaviour
{
    [Header("Road Settings")]
    public GameObject roadPrefab;
    public float segmentLength = 100f;
    public int segmentsAhead = 5;
    [Header("Player")]
    public Transform player;
    private float nextSpawnZ;
    private Queue<GameObject> activeSegments =
        new Queue<GameObject>();
    void Start()
    {
        if (roadPrefab == null || player == null)
        {
            Debug.LogError("Assign the Road Prefab and Player!");
            enabled = false;
            return;
        }
        nextSpawnZ = 0f;
        for (int i = 0; i < segmentsAhead; i++)
        {
            SpawnSegment();
        }
    }
    void Update()
    {
        if (player.position.z - (nextSpawnZ - segmentLength)
            < segmentsAhead * segmentLength)
        {
            SpawnSegment();
            DeleteOldSegment();
        }
    }
    void SpawnSegment()
    {
        GameObject segment = Instantiate(
            roadPrefab,
            new Vector3(0f, 0f, nextSpawnZ),
            Quaternion.identity
        );
        activeSegments.Enqueue(segment);
        nextSpawnZ -= segmentLength;
    }
    void DeleteOldSegment()
    {
        if (activeSegments.Count > segmentsAhead)
        {
            GameObject oldSegment = activeSegments.Dequeue();
            Destroy(oldSegment);
        }
    }
}
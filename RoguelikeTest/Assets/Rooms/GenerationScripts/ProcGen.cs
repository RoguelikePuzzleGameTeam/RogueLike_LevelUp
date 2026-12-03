using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ProcGen : MonoBehaviour
{

    [SerializeField] private HashSet<GameObject> rooms = new HashSet<GameObject>();
    [SerializeField] private GameObject startingRoom;
    [SerializeField] private Vector2 gridSize;
    [SerializeField] private float yOffset = 4;
    [SerializeField] private float xOffset = 4;

    void Start()
    {
        addRoomGrid();
    }

    void Update()
    {
        
    }

    private void removeRoom(GameObject room)
    {
        rooms.Remove(room);
        Destroy(room);
    }

    private void addRoomGrid()
    {
        for (int i = 0; i < gridSize.x; i++)
        {
            for (int j = 0; j < gridSize.y; j++)
            {
                var roomObjectClone = Instantiate(startingRoom, Vector3.zero, Quaternion.identity);
                roomObjectClone.transform.position = new Vector2(j * yOffset, i * xOffset);
                rooms.Add(roomObjectClone);
            }
        }
    }

}

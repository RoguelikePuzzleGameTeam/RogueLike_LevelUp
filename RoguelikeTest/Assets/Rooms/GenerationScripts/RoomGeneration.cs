using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomGeneration : MonoBehaviour
{
    private int[] roomPlan;

    [SerializeField] private int roomCount;
    private int minRooms;
    private int maxRooms;
    private List<int> endRooms;

    private int finalRoomIndex;
    private int itemRoomIndex;

    public Room baseRoom;
    public Room baseBossRoom;
    public Room baseItemRoom;
    private float roomSize;
    private Queue<int> roomQueue;
    private List<Room> spawnedRooms;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minRooms = 9;
        maxRooms = 15;
        roomSize = 5;
        spawnedRooms = new();
        SetUpRooms();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetUpRooms()
    {
        for (int i = 0; i < spawnedRooms.Count; i++)
        {
            Destroy(spawnedRooms[i].gameObject);
        }

        spawnedRooms.Clear();
        roomPlan = new int[100];
        roomCount = default;
        roomQueue = new Queue<int>();
        endRooms = new List<int>();

        VisitRoom(45);
        GenerateRooms();
    }

    void GenerateRooms()
    {
        while (roomQueue.Count > 0)
        {
            int index = roomQueue.Dequeue();
            int x = index % 10;

            bool created = false;

            if (x > 1 && Random.value > 0.2f) created |= VisitRoom(index - 1);
            if (x < 9 && Random.value > 0.2f) created |= VisitRoom(index + 1);
            if (index > 20 && Random.value < 0.2f) created |= VisitRoom(index - 10);
            if (index < 70 && Random.value < 0.2f) created |= VisitRoom(index + 10);

            if (!created)
            {
                endRooms.Add(index);
            }
        }

        if (roomCount < minRooms)
        {
            SetUpRooms();
            return;
        }

        SetUpSpecialRooms();
    }

    void SetUpSpecialRooms()
    {
        finalRoomIndex = endRooms.Count > 0 ? endRooms[endRooms.Count - 1] : -1;
        
        if (finalRoomIndex != -1)
        {
            if (spawnedRooms[endRooms.Count - 1] != null)
            {
                SpawnRoom(finalRoomIndex, baseBossRoom);
                DestroyRoomByDuplicateIndex(finalRoomIndex);
            }
        }

        do
        {
            itemRoomIndex = RandomEndRoom();
        } while (itemRoomIndex == finalRoomIndex);
   
        SpawnRoom(itemRoomIndex, baseItemRoom);
        DestroyRoomByDuplicateIndex(itemRoomIndex);

        if (itemRoomIndex == -1 || finalRoomIndex == -1)
        {
            SetUpRooms();
            return;
        }
        SetUpDoors();
    }

    void DestroyRoomByDuplicateIndex(int index)
    {
        for (int i = 0; i < spawnedRooms.Count; i++)
        {
            if (spawnedRooms[i].index == index)
            {
                Destroy(spawnedRooms[i].gameObject);
                spawnedRooms.RemoveAt(i);
                return;
            }
        }
    }
    
    void SetUpDoors()
    {
        for (int i = 0; i < spawnedRooms.Count; i ++) 
        {
            int index = spawnedRooms[i].index;
            GameObject doors = spawnedRooms[i].transform.Find("Doors").gameObject;
            GameObject top = doors.transform.Find("Top").gameObject;
            GameObject bottom = doors.transform.Find("Bottom").gameObject;
            GameObject right = doors.transform.Find("Right").gameObject;
            GameObject left = doors.transform.Find("Left").gameObject;

            if (index >= 10 && FindRoomIndex(index - 10) != null)
                top.GetComponent<SpriteRenderer>().enabled = true;

            if (index < 90 && FindRoomIndex(index + 10) != null)
                bottom.GetComponent<SpriteRenderer>().enabled = true;

            if (index % 10 > 0 && FindRoomIndex(index - 1) != null)
                left.GetComponent<SpriteRenderer>().enabled = true;

            if (index % 10 < 9 && FindRoomIndex(index + 1) != null)
                right.GetComponent<SpriteRenderer>().enabled = true;
        }
        Debug.Log(spawnedRooms.Count + "COUNT");
    }

    int RandomEndRoom()
    {
        if (endRooms.Count == 0) return -1;

        int randomIndex = Random.Range(0, endRooms.Count);
        int index = endRooms[randomIndex];

        endRooms.RemoveAt(randomIndex);
        return index;
    }

    private Room FindRoomIndex(int index)
    {
        for (int i = 0; i < spawnedRooms.Count; i++)
        {
            if (spawnedRooms[i].index == index)
            {
                Debug.Log(spawnedRooms[i]);
                return spawnedRooms[i];
            }
        }
        return null;
    }

    private int GetNeighbourCount(int index)
    {
        return roomPlan[index - 10] + roomPlan[index - 1] + roomPlan[index + 1] + roomPlan[index + 10];
    } 

    private bool VisitRoom(int index)
    {
        if (roomPlan[index] != 0 || GetNeighbourCount(index) > 1 || roomCount > maxRooms || Random.value > 0.5f)
        {
            return false;
        }

        roomQueue.Enqueue(index);
        roomPlan[index] = 1;
        roomCount++;

        SpawnRoom(index, baseRoom);

        return true;
    }

    private void SpawnRoom(int index, Room roomType)
    {
        int x = index % 10;
        int y = index / 10;
        Vector2 position = new Vector2(x * roomSize, -y * roomSize);
        Room newRoom = Instantiate(roomType, position, Quaternion.identity);
        newRoom.value = 1;
        newRoom.index = index;

        spawnedRooms.Add(newRoom);

    }
}

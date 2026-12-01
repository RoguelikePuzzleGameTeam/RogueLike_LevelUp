using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ProcGen : MonoBehaviour
{

    [SerializeField] private HashSet<GameObject> rooms = new HashSet<GameObject>();
    [SerializeField] private int roomCount = 0;
    [SerializeField] private GameObject startingRoom;
    [SerializeField] private Vector2 gridSize;
    [SerializeField] private float yOffset = 4;
    [SerializeField] private float xOffset = 4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        for (int i = 0; i < gridSize.x; i ++)
        {
            for (int j = 0; i < gridSize.y; j++)
            {
                var roomObjectClone = Instantiate(startingRoom, Vector3.zero, Quaternion.identity);
                roomObjectClone.transform.position = new Vector2(j * yOffset, i * xOffset);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}

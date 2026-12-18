using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;


[System.Serializable]
public class aiObjects
{
    //-------------->
    //declare our variables
    public string AIGroupName {get {return m_aiGroupName;} } 
    public GameObject objectPrefab {get {return m_prefab;} }
    public int maxAI {get {return m_maxAI;} }
    public int spawnRate {get {return m_spawnRate;} }
    public int spawnAmount {get {return m_maxSpawnAmount;} }
    public bool randomizeStats {get {return m_randomizeStats;} }
    public bool enableSpawner {get {return m_enableSpawner;} }

    //serialize private variables
    [Header("AI Group Stats")]    
    [SerializeField]
    private string m_aiGroupName;
    [SerializeField]
    private GameObject m_prefab;
    [SerializeField]
    [Range(0f, 30f)]
    private int m_maxAI;
    [SerializeField]
    [Range(0f, 20f)]
    private int m_spawnRate;
    [SerializeField]
    [Range(0f, 10f)]
    private int m_maxSpawnAmount;
    [SerializeField]
    [Header("Main Settings")]
    private bool m_randomizeStats;
    [SerializeField]
    private bool m_enableSpawner;

    //hailey's debugging corner

    public aiObjects(string Name, GameObject Prefab, int MaxAI, int SpawnRate, int SpawnAmount, bool RandomizeStats, bool EnableSpawner)
    {
        this.m_aiGroupName = Name;
        this.m_prefab = Prefab;
        this.m_maxAI = MaxAI;
        this.m_spawnRate = SpawnRate;
        this.m_maxSpawnAmount = SpawnAmount;
        this.m_randomizeStats = RandomizeStats;
        this.m_enableSpawner = EnableSpawner;
    }

    public void SetValues(int MaxAI, int SpawnRate, int SpawnAmount)
    {
        this.m_maxAI = MaxAI;
        this.m_spawnRate = SpawnRate;
        this.m_maxSpawnAmount = SpawnAmount;
    }
}

public class AISpawner : MonoBehaviour
{
    //-------------->
    //declare our variables
    public MantaMenu mMenu;
    public SharkMenu sMenu;

    //note: using list because we don't know the size of it, array would need to set size first
    public List<Transform> Waypoints = new List<Transform>();

    public float spawnTimer {get {return m_spawnTimer;} }
    public Vector3 spawnArea {get {return m_spawnArea;} }
    //serialize these private variabless
    [Header("Global Stats")]
    [Range(0f, 600f)]
    [SerializeField]
    private float m_spawnTimer;
    [SerializeField]
    private Color m_SpawnColor = new Color(1.000f, 0.000f, 0.300f); //use the color for the gizmo - set nice red default
    [SerializeField]
    private Vector3 m_spawnArea = new Vector3 (20f, 10f, 20f);

    //create array from new class
    [Header("Ai Groups Settings")]
    public aiObjects[] aiObject = new aiObjects[5];

    //Empty Game Object to keep our AI in
    private GameObject m_AIGroupSpawn;



    //Method for putting random values in the AI Group Setting
    void RandomizeGroups()
    {
        for(int i = 0; i < aiObject.Count(); i++)
        {
            if (aiObject[i].randomizeStats)
            {
                //aiObject[i].maxAI = Random.Range(1, 30);
                //aiObject[i] = new aiObjects(aiObject[i].AIGroupName, aiObject[i].objectPrefab, Random.Range(1, 30), Random.Range(1, 20), Random.Range(1, 10), aiObject[i].randomizeStats);
                aiObject[i].SetValues(UnityEngine.Random.Range(1, 30), UnityEngine.Random.Range(1, 20), UnityEngine.Random.Range(1, 10));
            }
        }        
    }

    //Method for creating the empty gameobject groups
    void CreateAIGroups()
    {
        for (int i = 0; i < aiObject.Count(); i++)
        {
            //create a new game object
            m_AIGroupSpawn = new GameObject(aiObject[i].AIGroupName);
            m_AIGroupSpawn.transform.parent = this.gameObject.transform;
            m_AIGroupSpawn.transform.position = Vector3.zero;
        }
    }

    //Method for detecting waypoints and adding them to our list :)
    void GetWayPoints()
    {
        //list standard library
        //look through nested children
        Transform[] wpList = transform.GetComponentsInChildren<Transform>();

        for(int i = 0; i < wpList.Length; i++)
        {
            if(wpList[i].tag == "Waypoint")
            {
                //add to the list
                Waypoints.Add(wpList[i]);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mMenu = GameObject.Find("Player(Diver)").GetComponent<MantaMenu>();
        sMenu = GameObject.Find("Player(Diver)").GetComponent<SharkMenu>();

        GetWayPoints();
        RandomizeGroups();
        CreateAIGroups();

        mMenu.GetMantas();
        sMenu.GetSharks();

        InvokeRepeating("SpawnNPC", 0.5f, spawnTimer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnNPC()
    {        
        //loop through all of the AI groups
        for(int i = 0; i < aiObject.Length; i++)
        {
            //check to make sure spawner is enabled
            if(aiObject[i].enableSpawner && aiObject[i].objectPrefab != null)
            {
                //make sure that AI group doesn't have max NPCs
                GameObject tempGroup = GameObject.Find(aiObject[i].AIGroupName);
                if(tempGroup.transform.childCount < aiObject[i].maxAI)
                {
                    //spawn random number of NPCs from 0 to Max Spawn Amount
                    for (int y = 0; y < UnityEngine.Random.Range(1, aiObject[i].spawnAmount); y++)
                    {
                        //get random rotation
                        Quaternion randomRotation = Quaternion.Euler(UnityEngine.Random.Range(-20, 20), UnityEngine.Random.Range(0, 360), 0);
                        //create spawned gameobject
                        GameObject tempSpawn;
                        tempSpawn = Instantiate(aiObject[i].objectPrefab, RandomPosition(), randomRotation);
                        //put spawned NPC as child of group
                        tempSpawn.transform.parent = tempGroup.transform;

                        //Debug.Log(tempGroup);
                    }
                }
            }
        }
    }

    //public method for Random Position within the Spawn Area
    public Vector3 RandomPosition()
    {
        //get a random position within our spawn area
        Vector3 randomPosition = new Vector3(
            UnityEngine.Random.Range(-spawnArea.x, spawnArea.x),
            UnityEngine.Random.Range(-spawnArea.y, spawnArea.y),
            UnityEngine.Random.Range(-spawnArea.z, spawnArea.z)
        );
        randomPosition = transform.TransformPoint(randomPosition * 0.5f);
        return randomPosition;
    }

    //public method for getting a random waypoint
    public Vector3 RandomWaypoint()
    {
        int randomWP = UnityEngine.Random.Range(0, (Waypoints.Count - 1));
        Vector3 randomWaypoint = Waypoints[randomWP].transform.position;
        return randomWaypoint;
    }

    //show the gizmos in color
    void OnDrawGizmos()
    {
        Gizmos.color = m_SpawnColor;
        Gizmos.DrawCube(transform.position, spawnArea);
    }
}

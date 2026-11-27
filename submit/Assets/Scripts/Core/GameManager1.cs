using System.Collections.Generic;
using UnityEngine;




public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Arena")]
    public Vector2 arenaSize = new Vector2(120f, 120f);   

    [Header("Player resource")]
    public float resourceRate = 1f;     
    public float resource;
    public const int TreeCost = 1, MossCost = 2, RifleCost = 4;

    [Header("Counts")]
    public int wolfCount = 8;
    public int caribouCount = 2;

    public SpawnManager spawner;
    public readonly List<Wolf> wolves = new List<Wolf>();
    public readonly List<Caribou> caribou = new List<Caribou>();
    public bool gameOver;

    void Awake() { Instance = this; }

    void Start()
    {
        
        spawner.SpawnInitialTrees(Random.Range(10, 21));        // !! temp , /\__fi x later when u do rest (donme)
        spawner.SpawnCaribou(caribouCount);
        spawner.SpawnWolfPack(wolfCount);
        
    }

    void Update()
    {
        if (gameOver) {
            return;
        }
        
        resource += resourceRate * Time.deltaTime;  
        HandleInput();
        CheckWinCondition();
    }

   
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)){
            TryBuy(TreeCost, spawner.SpawnTrees);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)){
            TryBuy(MossCost, spawner.SpawnMoss);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)){
            TryBuy(RifleCost, spawner.SpawnRifle);
        }
    }

    void TryBuy(int cost, System.Func<bool> spawn)
    {
        if (resource < cost)
        {
            return;
        }

        if (spawn())    // uf can be placed
        {
            resource -= cost;
        }
    }

    string resultText = "";
  
    void CheckWinCondition()
    {

        if (wolves.Count == 0 || caribou.Count == 0)
        {
            gameOver = true;
            Time.timeScale = 0;
            //show win indicator

            if (wolves.Count == 0){
                resultText = "Caribou Win!";
            }

            if (caribou.Count == 0){
                resultText = "Wolves Win!";
            }
        }
    }



    void OnGUI()
    {
        GUIStyle blackcolor = new GUIStyle(GUI.skin.label);
        blackcolor.normal.textColor = Color.black;
        blackcolor.fontSize = 14;

        GUI.Label(new Rect(10, 10, 400, 25), "Resource: " + (int)resource + "   [1] Trees 1   [2] Moss 2   [3] Rifle 4", blackcolor);

        if (gameOver)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, 40, 300, 30), resultText);
        }
    }

    public void NotifyWolfDied(Wolf w) {
        wolves.Remove(w); 
    }
    public void NotifyCaribouDied(Caribou c) { 
        caribou.Remove(c); 
    }
}

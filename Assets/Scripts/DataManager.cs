using UnityEngine;
using System;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public string currentPlayerName;
    public int currentPlayerScore;
    public struct BestPlayer
    {
        public string name;
        public int score;

        public Tuple<string, int> GetPlayer()
        {
            return Tuple.Create(name, score);
        }

        public void SetPlayer(string name, int score)
        {
            this.name = name;
            this.score = score;
        }
    }
    public BestPlayer bestPlayer;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("DataManager Instance created via Awake called.");
    }

    void Start()
    {
        bestPlayer = new BestPlayer();
        InitialPlayer();
        SetBestPlayer(currentPlayerName, currentPlayerScore);
    }

    private void InitialPlayer()
    {
        currentPlayerName = "Unknow Player";
        currentPlayerScore = 0;
    }
    
    private void SetBestPlayer(string name, int score)
    {
        bestPlayer.SetPlayer(name, score);
    }
}

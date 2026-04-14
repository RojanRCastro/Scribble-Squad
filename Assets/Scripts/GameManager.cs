using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentPlayerIndex = 0;
    public int totalPlayers = 3;

    public float roundTime = 60f;
    private float timer;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Debug.Log("Game Started");
        StartTurn();
    }

    void Update()
    {
        HandleTimer();
        
    }
    void StartTurn()
    {
        timer = roundTime;

        string word = WordManager.Instance.GetRandomWord();
        UIManager.Instance.SetWord(word);

        DrawingManager.Instance.ClearCanvas();

        Debug.Log("Player " + currentPlayerIndex + " turn. Word: " + word);
    }

    void HandleTimer()
    {
        timer -= Time.deltaTime;
        UIManager.Instance.UpdateTimer(timer);

        if (timer <= 0)
        {
            EndTurn();
        }
    }

    void EndTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % totalPlayers;
        StartTurn();
    }
}

using UnityEngine;

public class WordManager : MonoBehaviour
{
    public static WordManager Instance;

    public string[] words;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public string GetRandomWord()
        {
            if (words.Length == 0) return "No Words Available";
            return words[Random.Range(0, words.Length)];
    }
}

using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI wordText;
    public TextMeshProUGUI timerText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SetWord(string word)
    {
        wordText.text = word;
    }

    public void UpdateTimer(float time)
    {
        timerText.text = Mathf.Ceil(time).ToString();
    }

    public void OnClearPressed()
    {
        DrawingManager.Instance.ClearCanvas();
    }
}

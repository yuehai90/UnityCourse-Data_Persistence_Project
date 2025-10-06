using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(1000)]
public class MenuUiHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _bestScoreText;
    [SerializeField] private TMP_InputField playerNameInputField;
    void Start()
    {
        _bestScoreText.text = "LOADING...";
        UpdateScoreText();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void UpdateScoreText()
    {
        if (DataManager.Instance != null && DataManager.Instance.bestPlayer.GetPlayer().Item2 > 0)
        {
            var bestPlayer = DataManager.Instance.bestPlayer.GetPlayer();
            _bestScoreText.text = $"BEST SCORE: {bestPlayer.Item1} : {bestPlayer.Item2}";
        }
        else
        {
            _bestScoreText.text = "BEST SCORE: NO DATA";
        }

        if (DataManager.Instance != null)
        {
            Debug.Log("UpdateScoreText from MenuUiHandler.cs called. bestPlayer: " + DataManager.Instance.bestPlayer.GetPlayer());
            Debug.Log("Now _bestScoreText.text content is: " + _bestScoreText.text);
        }
        else
        {
            Debug.Log("DataManager Instance is null in MenuUiHandler.cs");
        }
    }

    public void OnSubmitNameInput()
    {
        Debug.Log("OnSubmitNameInput called. Input name is: " + playerNameInputField.text);
        DataManager.Instance.currentPlayerName = playerNameInputField.text;
    }
}

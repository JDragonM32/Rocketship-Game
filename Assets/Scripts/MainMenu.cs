using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    UIDocument uiDocument;
    Button startButton;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        startButton = root.Q<Button>("StartBtn");
        startButton.RegisterCallback<ClickEvent>(StartButtonClick);
    }

    void StartButtonClick(ClickEvent evt)
    {
        Debug.Log("Start Button Clicked");
        SceneManager.LoadScene("SampleScene");

    }

    void Update()
    {
        
    }
}

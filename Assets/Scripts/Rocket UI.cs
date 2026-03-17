using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class RocketUI : MonoBehaviour
{
    [SerializeField] Rocketship rocketMove;
    UIDocument uIDocument;
    Label coinLabel;
    ProgressBar fuelBar;

    private void OnEnable()
    {
        uIDocument = GetComponent<UIDocument>();
        var root = uIDocument.rootVisualElement;

        coinLabel = root.Q<Label>("CoinText");
        fuelBar = root.Q<ProgressBar>("FuelProgressBar");
    }
    void Update()
    {
        coinLabel.text = "Coins : " + rocketMove.coins.ToString();
        fuelBar.value = rocketMove.fuel;
    }
}

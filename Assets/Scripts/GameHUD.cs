using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [Header("Labels")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text creaturesText;
    [SerializeField] private TMP_Text foodText;

    [Header("End")]
    [SerializeField] private TMP_Text endText;
    [SerializeField] private GameObject restartButton;

    void OnEnable()
    {
        gameManager.OnTimeChanged.AddListener(ShowTime);
        gameManager.OnCreatureCountChanged.AddListener(ShowCreatures);
        gameManager.OnFoodLeftChanged.AddListener(ShowFood);
        gameManager.OnWon.AddListener(ShowWin);
        gameManager.OnLost.AddListener(ShowLose);
    }

    void OnDisable()
    {
        gameManager.OnTimeChanged.RemoveListener(ShowTime);
        gameManager.OnCreatureCountChanged.RemoveListener(ShowCreatures);
        gameManager.OnFoodLeftChanged.RemoveListener(ShowFood);
        gameManager.OnWon.RemoveListener(ShowWin);
        gameManager.OnLost.RemoveListener(ShowLose);
    }

    void ShowTime(float timeLeft)
    {
        timeText.text = $"Time: {timeLeft:0}";
    }

    void ShowCreatures(int count)
    {
        creaturesText.text = $"Creatures: {count}";
    }

    void ShowFood(int foodLeft)
    {
        foodText.text = $"Food left: {foodLeft}";
    }

    void ShowWin()
    {
        endText.text = "You win!";
        restartButton.SetActive(true);
    }

    void ShowLose()
    {
        endText.text = "You lose!";
        restartButton.SetActive(true);
    }
}


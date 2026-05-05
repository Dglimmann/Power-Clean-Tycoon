using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private int displayedMoney = 0;
    [SerializeField] private float exactMoney = 0;
    [SerializeField] private float moneyPerFullClean = 100f;
    [SerializeField] private float completeAt = 0.90f;

    private bool completed = false;
        private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {

    }

    public void OnCleaningProgress(float progressDelta, float CleanPercent)
    {
        if (completed) return;

        exactMoney += progressDelta * moneyPerFullClean;
        displayedMoney = Mathf.FloorToInt(exactMoney);
        UIController.Instance.UpdateUIMoney(displayedMoney, CleanPercent);
        //UIController.Instance

        if (CleanPercent >= completeAt)
        {
            completed = true;
            UIController.Instance.ShowLevelCompletePanel();
            LevelManager.Instance.CompleteLevel();
        }
    }

}
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public int currentLevel;
    public GameObject[] levelObjects;
    private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;
    }
    private void StartLevel(int levelIndex)
    {
        LoadNewObjectForLevel(levelIndex);
    }
    private void Start()
    {
        StartLevel(currentLevel);
    }
    public void CompleteLevel()
    {
        currentLevel++;
        LoadNextLevel();
    }
    private void LoadNextLevel()
    {
        StartLevel(currentLevel);
    }
    private void LoadNewObjectForLevel(int levelIndex)
    {
        /*if (levelIndex < levelObjects.Length)
        {
            for (int i = 0; i < levelObjects.Length; i++)
            {
                levelObjects[i].SetActive(i == levelIndex);
            }
        }
        else
        {
            Debug.Log("No more levels! You completed the game!");
            // Optionally, you could loop back to the first level or show a completion screen here.
        }*/
    }
}

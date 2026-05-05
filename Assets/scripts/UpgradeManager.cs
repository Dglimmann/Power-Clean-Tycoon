using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    public int BrushSizeLevel { get; private set; } = 0;
    public int BrushStrengthLevel { get; private set; } = 0;
    public float BaseBrushSize = 0.08f; // Base size in UV space
    public float BaseBrushStrength = 1f; // Base strength multiplier
    public float BrushSizeIncrement = 0.02f; // Size increase per level in UV space
    public float BrushStrengthIncrement = 0.25f; // Strength increase per level as a multiplier
    public int Price;

    private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        GetCurrentUpgradeLevels();
    }
    private void GetCurrentUpgradeLevels()
    {
        BrushSizeLevel = PlayerPrefs.GetInt("BrushSizeLevel", 0);
        BrushStrengthLevel = PlayerPrefs.GetInt("BrushStrengthLevel", 0);
    }
    public void UpgradeBrushSize()
    {
        BrushSizeLevel++;
        PlayerPrefs.SetInt("BrushSizeLevel", BrushSizeLevel);
    }
    public void UpgradeBrushStrength()
    {
        BrushStrengthLevel++;
        PlayerPrefs.SetInt("BrushStrengthLevel", BrushStrengthLevel);   
    }
        public float GetCurrentBrushSize()
    {
        return BaseBrushSize + BrushSizeLevel * BrushSizeIncrement;
        //return Mathf.Min(BaseBrushSize + BrushSizeLevel * BrushSizeIncrement, MaxBrushSize);
    }
    public float GetCurrentBrushStrength()
    {
        return BaseBrushStrength * (1f + BrushStrengthLevel * BrushStrengthIncrement);
        //return Mathf.Min(BaseBrushStrength * (1f + BrushStrengthLevel * BrushStrengthIncrement), MaxBrushStrength);
    }
}

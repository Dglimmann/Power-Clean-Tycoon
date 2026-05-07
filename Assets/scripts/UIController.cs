using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }

    public GameObject shopPanel;
    public GameObject greyShopPanel;
    private CanvasGroup greyGroup;
    private Button greyPanelButton;
    private Image greyPanelImage;
    private RectTransform shopPanelRect;
    private Vector2 openPosition = Vector2.zero;
    private Vector2 closedPosition;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private GameObject levelCompletePanel;

    IEnumerator OpenShopAnimationCoroutine()
    {
        float t = 0f;
        Vector2 currentPosition = shopPanelRect.anchoredPosition;
        while (t < 1f){
        t += Time.deltaTime * 3.5f; 
        t = Mathf.Clamp01(t);
        float smoothT = t * t * (3f - 2f * t); // Smoothstep easing
        shopPanelRect.anchoredPosition = Vector2.Lerp(currentPosition, openPosition, smoothT);
        GreyShopPanelOpacity(0.3f*smoothT); // Fade in grey panel
        yield return null;
        }
        shopPanelRect.anchoredPosition = openPosition;
        GreyShopPanelOpacity(0.3f); // Ensure grey panel is fully visible
    }
    IEnumerator CloseShopAnimationCoroutine()
    {
        float t = 0f;
        Vector2 currentPosition = shopPanelRect.anchoredPosition;
        while (t < 1f){
        t += Time.deltaTime * 3.5f; 
        t = Mathf.Clamp01(t);
        float smoothT = t * t * (3f - 2f * t); // Smoothstep easing
        shopPanelRect.anchoredPosition = Vector2.Lerp(currentPosition, closedPosition, smoothT); 
        GreyShopPanelOpacity(0.3f * (1f - smoothT)); // Fade out grey panel
        yield return null;
        }
        shopPanelRect.anchoredPosition = closedPosition;
        GreyShopPanelOpacity(0f); // Ensure grey panel is fully transparent
        greyGroup.blocksRaycasts = false;
        greyGroup.interactable = false;
        greyPanelButton.interactable = false;
        greyPanelImage.raycastTarget = false;
    }
    


    private void Awake()
    {
        if (Instance != null)
            Destroy(gameObject);
        else
            Instance = this;
    }
    private void Start()
    {
        shopPanelRect = shopPanel.GetComponent<RectTransform>();

        Canvas.ForceUpdateCanvases();

        RectTransform parentRect = shopPanelRect.parent as RectTransform;

        float targetHeight = parentRect.rect.height * 0.896f;
        float targetWidth = parentRect.rect.width * 0.815f;

        shopPanelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
        shopPanelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);

        Canvas.ForceUpdateCanvases();

        openPosition = Vector2.zero;
        closedPosition = new Vector2(0, -shopPanelRect.rect.height);

        shopPanelRect.anchoredPosition = closedPosition;

        greyGroup = greyShopPanel.GetComponent<CanvasGroup>();
        greyPanelButton = greyShopPanel.GetComponent<Button>();
        greyPanelImage = greyShopPanel.GetComponent<Image>();

        GreyShopPanelOpacity(0f);

        greyGroup.blocksRaycasts = false;
        greyGroup.interactable = false;
        greyPanelButton.interactable = false;
        greyPanelImage.raycastTarget = false;
    }

    public void OpenShop()
    {
        StopAllCoroutines();
        StartCoroutine(OpenShopAnimationCoroutine());
        greyGroup.blocksRaycasts = true;
        greyGroup.interactable = true;
        greyPanelButton.interactable = true;
        greyPanelImage.raycastTarget = true;
    }
    public void CloseShop()
    {
        StopAllCoroutines();
        StartCoroutine(CloseShopAnimationCoroutine());
    }
    private void GreyShopPanelOpacity(float value){
        if (greyGroup != null)       
        {
            greyGroup.alpha = value;
        }
    }
    public void UpdateUIMoney(int money,float CleanPercent)
    {
        if (moneyText != null)
            moneyText.text = "Money: " + money;

        if (progressText != null)
            progressText.text = "Clean: " + Mathf.RoundToInt(CleanPercent * 100f) + "%";
    }
    public void ShowLevelCompletePanel()
    {
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(true);

    }
}
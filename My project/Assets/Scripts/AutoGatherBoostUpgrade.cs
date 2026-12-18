using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class AutoGatherBoostUpgrade : MonoBehaviour
{
    [Header("연결")]
    public ResourceManager resourceManager;
    public AutoGatherUpgrade autoGatherUpgrade; // 기존 자동 벌목기 버튼
    public TextMeshProUGUI buttonText;

    [Header("설정")]
    public float unlockCost = 30f;        // 필요한 목재 수량
    public float bonusMultiplier = 2f;    // 채굴량 배율 (2배)

    [Header("글자 색상 설정")]
    public Color disabledTextColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    public Color activeTextColor = Color.white;
    public Color unlockedTextColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    private Button upgradeButton;
    private bool isUnlocked = false;

    void Awake()
    {
        upgradeButton = GetComponent<Button>();
        upgradeButton.onClick.AddListener(BuyBoost);
    }

    void Start()
    {
        UpdateButtonState();
    }

    void Update()
    {
        if (resourceManager == null) return;

        if (isUnlocked)
        {
            if (upgradeButton.interactable)
            {
                upgradeButton.interactable = false;
            }
            return;
        }

        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        bool canBuy = resourceManager != null && resourceManager.wood >= unlockCost;
        upgradeButton.interactable = canBuy;

        if (buttonText != null)
        {
            buttonText.color = canBuy ? activeTextColor : disabledTextColor;
        }

        UpdateButtonText();
    }

    public void BuyBoost()
    {
        if (resourceManager == null || isUnlocked) return;
        if (resourceManager.wood < unlockCost) return;

        resourceManager.wood -= unlockCost;
        isUnlocked = true;

        // 1. 이미 돌아가고 있는 벌목기들의 초당 채굴량을 2배로 증가
        resourceManager.woodPerSecond *= bonusMultiplier;

        // 2. 앞으로 구매할 벌목기의 효율도 2배로 증가 & 버튼 텍스트 즉시 갱신
        if (autoGatherUpgrade != null)
        {
            float oldBonus = autoGatherUpgrade.woodPerSecBonus;
            float newBonus = oldBonus * bonusMultiplier;
            autoGatherUpgrade.woodPerSecBonus = newBonus;

            // 기존 벌목기 버튼의 텍스트에서 "(+1.0/s)" 같은 부분을 "(+2.0/s)"로 교체
            if (autoGatherUpgrade.buttonText != null)
            {
                string oldText = $"(+{oldBonus:F1}/s)";
                string newText = $"(+{newBonus:F1}/s)";
                autoGatherUpgrade.buttonText.text = autoGatherUpgrade.buttonText.text.Replace(oldText, newText);
            }
        }

        resourceManager.AddLog($"벌목기 강화 완료! 모든 벌목기 채굴량이 {bonusMultiplier}배가 됩니다.");

        upgradeButton.interactable = false;
        if (buttonText != null)
        {
            buttonText.color = unlockedTextColor;
        }

        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (buttonText == null) return;

        if (isUnlocked)
        {
            buttonText.text = $"벌목기 강화 (완료)\n자동 채굴량 {bonusMultiplier}배 적용 중";
        }
        else
        {
            buttonText.text = $"벌목기 강화 (채굴 {bonusMultiplier}배)\n비용: {Mathf.FloorToInt(unlockCost)} 목재";
        }
    }
}
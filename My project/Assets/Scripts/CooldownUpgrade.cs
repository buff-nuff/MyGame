using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class CooldownUpgrade : MonoBehaviour
{
    [Header("연결")]
    public ResourceManager resourceManager;
    public ButtonCooldown gatherButtonCooldown; // 기존 나무 채집 버튼의 ButtonCooldown
    public TextMeshProUGUI buttonText;

    [Header("설정")]
    public float unlockCost = 40f;              // 필요한 목재 수량
    public float cooldownMultiplier = 0.5f;     // 0.5면 쿨타임 절반으로 단축

    [Header("글자 색상 설정")]
    public Color disabledTextColor = new Color(0.35f, 0.35f, 0.35f, 1f); // 구매 불가 (어두운 회색)
    public Color activeTextColor = Color.white;                           // 구매 가능 (밝은 흰색)
    public Color unlockedTextColor = new Color(0.3f, 0.3f, 0.3f, 1f);     // 구매 완료 후 (어두운 회색)

    private Button upgradeButton;
    private bool isUnlocked = false;

    void Awake()
    {
        upgradeButton = GetComponent<Button>();
        upgradeButton.onClick.AddListener(BuyCooldownUpgrade);
    }

    void Start()
    {
        UpdateButtonState();
    }

    void Update()
    {
        if (resourceManager == null) return;

        // 이미 구매했으면 무조건 비활성화 유지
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

    public void BuyCooldownUpgrade()
    {
        if (resourceManager == null || isUnlocked) return;
        if (resourceManager.wood < unlockCost) return;

        resourceManager.wood -= unlockCost;
        isUnlocked = true;

        // 기존 나무 채집 버튼의 쿨타임 단축
        if (gatherButtonCooldown != null)
        {
            float oldCooldown = gatherButtonCooldown.cooldownDuration;
            gatherButtonCooldown.cooldownDuration *= cooldownMultiplier;

            resourceManager.AddLog($"숙련된 벌목! 채집 쿨타임이 {oldCooldown:F1}초 → {gatherButtonCooldown.cooldownDuration:F1}초로 줄어들었습니다.");
        }
        else
        {
            resourceManager.AddLog("숙련된 벌목 업그레이드 완료!");
        }

        // 버튼 완전 비활성화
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
            buttonText.text = "숙련된 벌목 (완료)\n채집 쿨타임 절반 적용 중";
        }
        else
        {
            buttonText.text = $"숙련된 벌목 (쿨타임 절반)\n비용: {Mathf.FloorToInt(unlockCost)} 목재";
        }
    }
}
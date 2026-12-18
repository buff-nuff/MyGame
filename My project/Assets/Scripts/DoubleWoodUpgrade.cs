using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class DoubleWoodUpgrade : MonoBehaviour
{
    [Header("연결")]
    public ResourceManager resourceManager;
    public Button gatherWoodButton;      // 기존 나무 채집 버튼
    public TextMeshProUGUI buttonText;   // 이 업그레이드 버튼의 글자

    [Header("설정")]
    public float unlockCost = 20f;       // 필요한 목재 수량

    [Header("글자 색상 설정")]
    public Color disabledTextColor = new Color(0.6f, 0.6f, 0.6f, 1f); // 구매 불가일 때 (조금 더 밝은 회색)
    public Color activeTextColor = new Color(0.1f, 0.1f, 0.1f, 1f);   // 구매 가능(활성화)일 때 (더 어두운 색)
    public Color unlockedTextColor = new Color(0.4f, 0.4f, 0.4f, 1f); // 구매 완료 후 색상

    private Button upgradeButton;
    private bool isUnlocked = false;     // 이미 2배를 샀는지 체크

    void Awake()
    {
        upgradeButton = GetComponent<Button>();
        upgradeButton.onClick.AddListener(BuyDoubleWood);
    }

    void Start()
    {
        UpdateButtonState();
    }

    void Update()
    {
        // 이미 업그레이드를 마쳤으면 더 이상 상태를 바꾸지 않고 잠금 유지
        if (resourceManager == null || isUnlocked) return;
        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        bool canBuy = resourceManager != null && resourceManager.wood >= unlockCost;
        upgradeButton.interactable = canBuy;

        if (buttonText != null)
        {
            // 활성화(구매 가능)되면 더 어두운 색, 아니면 밝은 색으로 변경
            buttonText.color = canBuy ? activeTextColor : disabledTextColor;
        }

        UpdateButtonText();
    }

    public void BuyDoubleWood()
    {
        if (resourceManager == null || isUnlocked) return;
        if (resourceManager.wood < unlockCost) return;

        // 비용 차감 및 완료 처리
        resourceManager.wood -= unlockCost;
        isUnlocked = true;

        // 기존 나무 채집 버튼에 +1 추가 (총 2배 획득)
        if (gatherWoodButton != null)
        {
            gatherWoodButton.onClick.AddListener(AddBonusWood);
        }

        resourceManager.AddLog("도끼 강화 완료! 이제 나무 채집량이 2배가 됩니다.");

        // 버튼 완전 비활성화 (다시는 눌리지 않게 잠금)
        upgradeButton.interactable = false;

        if (buttonText != null)
        {
            buttonText.color = unlockedTextColor;
        }

        UpdateButtonText();
    }

    private void AddBonusWood()
    {
        if (resourceManager != null)
        {
            resourceManager.wood += 1f;
            resourceManager.AddLog("강화 효과로 나무 1개를 추가로 얻었습니다!");
        }
    }

    private void UpdateButtonText()
    {
        if (buttonText == null) return;

        if (isUnlocked)
        {
            buttonText.text = "도끼 강화 (완료)\n채집량 2배 적용 중";
        }
        else
        {
            buttonText.text = $"도끼 강화 (채집 2배)\n비용: {Mathf.FloorToInt(unlockCost)} 목재";
        }
    }
}
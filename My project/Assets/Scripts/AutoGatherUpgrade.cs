using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class AutoGatherUpgrade : MonoBehaviour
{
    [Header("연결")]
    public ResourceManager resourceManager;
    public TextMeshProUGUI buttonText;

    [Header("시설 설정")]
    public string facilityName = "자동 벌목기";
    public float baseCost = 10f;          // 첫 구매 비용
    public float costMultiplier = 1.25f;  // 구매할 때마다 비용이 늘어나는 배율
    public float woodPerSecBonus = 1f;    // 1개당 늘어나는 초당 목재 획득량

    private Button button;
    private int count = 0;
    private float currentCost;

    void Awake()
    {
        button = GetComponent<Button>();
        currentCost = baseCost;
        button.onClick.AddListener(BuyUpgrade);
    }

    void Start()
    {
        UpdateButtonText();
    }

    void Update()
    {
        if (resourceManager == null) return;

        // 목재가 현재 비용 이상일 때만 구매 버튼 활성화
        button.interactable = resourceManager.wood >= currentCost;
    }

    public void BuyUpgrade()
    {
        if (resourceManager == null || resourceManager.wood < currentCost) return;

        // 비용 차감 및 자동 획득량 증가
        resourceManager.wood -= currentCost;
        resourceManager.woodPerSecond += woodPerSecBonus;
        count++;

        // 로그 출력
        resourceManager.AddLog($"{facilityName} 구매! (보유: {count}개, +{woodPerSecBonus:F1}/s)");

        // 다음 구매 비용 상승 (올림 처리해서 정수로 깔끔하게 표시)
        currentCost = Mathf.Ceil(baseCost * Mathf.Pow(costMultiplier, count));

        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (buttonText != null)
        {
            buttonText.text = $"{facilityName} ({count})\n비용: {Mathf.FloorToInt(currentCost)} 목재 (+{woodPerSecBonus:F1}/s)";
        }
    }
}
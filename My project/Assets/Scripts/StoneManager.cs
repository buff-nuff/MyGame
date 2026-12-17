using UnityEngine;
using TMPro;

public class StoneManager : MonoBehaviour
{
    [Header("기존 매니저 연결 (로그 출력용)")]
    public ResourceManager resourceManager;

    [Header("돌 자원 수치")]
    public float stone = 0f;
    public float stonePerSecond = 0f;

    [Header("UI 연결")]
    public TextMeshProUGUI stoneText;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (stonePerSecond > 0f)
        {
            stone += stonePerSecond * Time.deltaTime;
            UpdateUI();
        }
    }

    // 버튼 클릭 시 호출할 돌 채집 함수
    public void GatherStone()
    {
        float amount = 1f;
        stone += amount;

        if (resourceManager != null)
        {
            resourceManager.AddLog($"돌을 {amount}개 채집했습니다.");
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (stoneText != null)
        {
            if (stonePerSecond > 0f)
            {
                stoneText.text = $"돌: {Mathf.FloorToInt(stone)} (+{stonePerSecond:F1}/s)";
            }
            else
            {
                stoneText.text = $"돌: {Mathf.FloorToInt(stone)}";
            }
        }
    }
}
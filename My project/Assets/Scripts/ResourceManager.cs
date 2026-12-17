using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ResourceManager : MonoBehaviour
{
    [Header("자원 수치")]
    public float wood = 0f;
    public float woodPerSecond = 0f;

    [Header("UI 연결")]
    public TextMeshProUGUI woodText;
    public TextMeshProUGUI logText;

    [Header("로그 설정")]
    public int maxLogLines = 15;
    private List<string> logMessages = new List<string>();

    void Start()
    {
        AddLog("게임이 시작되었습니다.");
        UpdateUI();
    }

    void Update()
    {
        // 자동 획득량이 0보다 크면 매 프레임마다 자원을 더해줌
        if (woodPerSecond > 0f)
        {
            wood += woodPerSecond * Time.deltaTime;
            UpdateUI();
        }
    }

    // 버튼 클릭 시 호출할 나무 채집 함수
    public void GatherWood()
    {
        float amount = 1f;
        wood += amount;
        AddLog($"나무를 {amount}개 채집했습니다.");
        UpdateUI();
    }

    // UI 텍스트 갱신
    private void UpdateUI()
    {
        if (woodText != null)
        {
            // 소수점은 버리고 정수로 표시 (자동 획득량이 있으면 초당 수치도 함께 표시)
            if (woodPerSecond > 0f)
            {
                woodText.text = $"목재: {Mathf.FloorToInt(wood)} (+{woodPerSecond:F1}/s)";
            }
            else
            {
                woodText.text = $"목재: {Mathf.FloorToInt(wood)}";
            }
        }
    }

    // 우측 패널에 로그 한 줄 추가
    public void AddLog(string message)
    {
        logMessages.Add(message);

        // 최대 줄 수를 넘기면 가장 오래된 로그부터 삭제
        if (logMessages.Count > maxLogLines)
        {
            logMessages.RemoveAt(0);
        }

        if (logText != null)
        {
            logText.text = string.Join("\n", logMessages);
        }
    }
}
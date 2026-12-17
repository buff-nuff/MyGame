using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LogClipper : MonoBehaviour
{
    [Header("연결할 UI")]
    public RectTransform logPanel;
    public TextMeshProUGUI logText;

    [Header("패널 안쪽 여백")]
    public float padding = 20f;

    void Awake()
    {
        if (logPanel == null || logText == null)
        {
            Debug.LogWarning("LogClipper: logPanel과 logText를 연결해주세요.");
            return;
        }

        // 패널 영역 밖으로 나가는 글씨를 잘라주는 마스크 추가
        if (logPanel.GetComponent<RectMask2D>() == null)
        {
            logPanel.gameObject.AddComponent<RectMask2D>();
        }

        // 텍스트 영역을 패널 안쪽 여백에 맞춰 자동 조절
        RectTransform textRect = logText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(padding, padding);
        textRect.offsetMax = new Vector2(-padding, -padding);

        // 자동 줄바꿈 활성화 및 최신 로그가 아래쪽에 붙도록 정렬
        logText.enableWordWrapping = true;
        logText.overflowMode = TextOverflowModes.Truncate;
        logText.verticalAlignment = VerticalAlignmentOptions.Bottom;
    }
}
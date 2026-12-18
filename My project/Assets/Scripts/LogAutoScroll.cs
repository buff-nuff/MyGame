using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LogAutoScroll : MonoBehaviour
{
    [Header("연결")]
    public ScrollRect scrollRect;
    public TextMeshProUGUI logText;

    private string lastText = "";

    void LateUpdate()
    {
        if (scrollRect == null || logText == null) return;

        // 로그 텍스트 내용이 바뀌었을 때(새 로그가 추가됐을 때)
        if (logText.text != lastText)
        {
            lastText = logText.text;

            // 레이아웃 크기를 즉시 다시 계산한 뒤 스크롤을 맨 아래(0)로 이동
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
}
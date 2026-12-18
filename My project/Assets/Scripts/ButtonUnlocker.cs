using System.Collections.Generic;
using UnityEngine;

public class ButtonUnlocker : MonoBehaviour
{
    [System.Serializable]
    public class UnlockRule
    {
        public string label;              // 인스펙터에서 구분하기 위한 이름 (예: 자동 벌목기)
        public GameObject targetButton;   // 해금할 버튼 오브젝트
        public float requiredWood = 5f;   // 해금에 필요한 목재 수량
        public string unlockLogMessage;   // 해금될 때 로그에 띄울 문구 (비워두면 출력 안 함)

        [HideInInspector]
        public bool isUnlocked = false;
    }

    [Header("연결")]
    public ResourceManager resourceManager;

    [Header("해금 규칙 목록")]
    public List<UnlockRule> unlockRules = new List<UnlockRule>();

    void Start()
    {
        // 게임 시작 시 모든 대상 버튼을 숨김 처리
        foreach (var rule in unlockRules)
        {
            if (rule.targetButton != null)
            {
                rule.targetButton.SetActive(false);
                rule.isUnlocked = false;
            }
        }
    }

    void Update()
    {
        if (resourceManager == null) return;

        foreach (var rule in unlockRules)
        {
            // 이미 해금됐거나 버튼이 비어있으면 건너뜀
            if (rule.isUnlocked || rule.targetButton == null) continue;

           // 목재가 조건 이상 모이면 버튼 활성화
            if (resourceManager.wood >= rule.requiredWood)
            {
                rule.isUnlocked = true;
                rule.targetButton.SetActive(true);

                // 로그 문구가 비어 있으면 Label 이름을 이용해 기본 문구 출력
                string msg = string.IsNullOrEmpty(rule.unlockLogMessage)
                    ? $"[해금] {rule.label} 버튼이 열렸습니다!"
                    : rule.unlockLogMessage;

                // 노란색으로 강조해서 로그에 출력
                resourceManager.AddLog($"<color=#FFD700>{msg}</color>");
                Debug.Log(msg); // 콘솔 창에서도 확인 가능
            }
        }
    }
}
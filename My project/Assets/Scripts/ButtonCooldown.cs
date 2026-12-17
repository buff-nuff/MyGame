using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonCooldown : MonoBehaviour
{
    [Header("쿨타임 설정")]
    public float cooldownDuration = 1.5f;

    [Header("게이지 이미지 연결")]
    public Image cooldownOverlay;

    private Button button;
    private bool isCoolingDown = false;

    void Awake()
    {
        button = GetComponent<Button>();

        // 쿨타임 오버레이 이미지 초기 설정
        if (cooldownOverlay != null)
        {
            cooldownOverlay.type = Image.Type.Filled;
            cooldownOverlay.fillMethod = Image.FillMethod.Horizontal;
            cooldownOverlay.fillOrigin = (int)Image.OriginHorizontal.Left;
            cooldownOverlay.fillAmount = 0f;
            cooldownOverlay.raycastTarget = false; // 버튼 클릭을 방해하지 않도록 설정
        }

        // 버튼이 클릭될 때 자동으로 쿨타임 코루틴 시작
        button.onClick.AddListener(StartCooldown);
    }

    public void StartCooldown()
    {
        if (isCoolingDown || cooldownDuration <= 0f) return;
        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        isCoolingDown = true;
        button.interactable = false;

        float elapsed = 0f;
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 1f;
        }

        while (elapsed < cooldownDuration)
        {
            elapsed += Time.deltaTime;
            if (cooldownOverlay != null)
            {
                cooldownOverlay.fillAmount = 1f - (elapsed / cooldownDuration);
            }
            yield return null;
        }

        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 0f;
        }

        button.interactable = true;
        isCoolingDown = false;
    }
}
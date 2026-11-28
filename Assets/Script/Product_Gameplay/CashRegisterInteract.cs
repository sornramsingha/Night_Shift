using UnityEngine;

public class CashRegisterInteract : MonoBehaviour
{
    [Header("เอฟเฟกต์ตอนเมาส์ชี้")]
    [Tooltip("ขนาดที่จะขยายขึ้นตอนเมาส์ชี้")]
    public float hoverScaleMultiplier = 1.08f;
    [Tooltip("ความเร็วในการขยายและหดกลับ")]
    public float scaleSpeed = 12f;
    [Tooltip("ถ้าติ๊กถูก จะขยายเฉพาะตอนที่รับเงินจากลูกค้าแล้วเท่านั้น")]
    public bool onlyHoverAfterTakingMoney = false;

    private Vector3 originalScale;
    private bool isHovering = false;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnDisable()
    {
        isHovering = false;
        transform.localScale = originalScale;
    }

    void Update()
    {
        bool shouldEnlarge = isHovering && CanInteract();
        if (shouldEnlarge && onlyHoverAfterTakingMoney)
        {
            shouldEnlarge = CheckoutManager.Instance != null && CheckoutManager.Instance.hasReceivedMoney;
        }

        Vector3 targetScale = shouldEnlarge ? originalScale * hoverScaleMultiplier : originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }

    void OnMouseEnter()
    {
        isHovering = true;
    }

    void OnMouseExit()
    {
        isHovering = false;
    }

    void OnMouseDown()
    {
        if (!CanInteract()) return;

        isHovering = false;
        CheckoutManager.Instance.OpenRegister();
    }

    private bool CanInteract()
    {
        if (DialogueManager.Instance != null && !DialogueManager.Instance.isFacingFront) return false;
        if (CheckoutManager.Instance == null || CheckoutManager.Instance.isCheckoutOpen) return false;
        if (LightRepairMinigame.Instance != null && LightRepairMinigame.Instance.isPlaying) return false;
        return true;
    }
}
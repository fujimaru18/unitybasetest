
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private RectTransform icon;
    [SerializeField] private Animator animator;

    private Interactable current;
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        current = FindNearest();
        UpdateIcon();

        if (current != null && MousePressedOnIcon())
        {
            if (animator)
                animator.SetTrigger("isInteracting");

            if (player)
                player.Lock(1.5f);

            current.Interact();
        }
    }

    private Interactable FindNearest()
    {
        Interactable best = null;
        float bestDistance = float.MaxValue;

        foreach (var item in Interactable.All)
        {
            if (item == null) continue;

            Vector3 offset = item.Point - transform.position;
            offset.y = 0f;

            float d = offset.magnitude;

            if (d <= item.range && d < bestDistance)
            {
                best = item;
                bestDistance = d;
            }
        }

        return best;
    }

    private void UpdateIcon()
    {
        if (!icon) return;

        Camera cam = Camera.main;
        Vector3 screen = current != null && cam != null
            ? cam.WorldToScreenPoint(current.Point)
            : Vector3.back;

        bool visible = current != null && screen.z > 0;

        if (icon.gameObject.activeSelf != visible)
            icon.gameObject.SetActive(visible);

        if (visible)
            icon.position = screen;
    }

    private bool MousePressedOnIcon()
    {
        if (!Input.GetMouseButtonDown(0) || !icon)
            return false;

        if (!icon.gameObject.activeInHierarchy)
            return false;

        return RectTransformUtility.RectangleContainsScreenPoint(
            icon,
            Input.mousePosition,
            null
        );
    }

    private void OnDisable()
    {
        if (icon)
            icon.gameObject.SetActive(false);
    }
}

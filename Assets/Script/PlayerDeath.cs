using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private float deathHeight = 5f;
    [SerializeField] private float fallbackEndGameDelay = 1.0f;

    [Header("References")]
    [SerializeField] private PlayerAnimator playerAnimator;
    [SerializeField] private EndGame endGame;
    [SerializeField] private Collider fbx2Collider;
    [SerializeField] private Player player;

    private bool isDead;
    private bool endGameTriggered;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (isDead || fbx2Collider == null)
            return;

        Transform hitTransform = hit.collider.transform;

        bool hitFbx2 =
            hit.collider == fbx2Collider ||
            hitTransform.IsChildOf(fbx2Collider.transform);

        if (!hitFbx2)
            return;

        if (hit.normal.y > 0.5f && transform.position.y <= deathHeight)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (player != null)
            player.enabled = false;

        if (playerAnimator != null)
        {
            playerAnimator.PlayDeath();
            if (fallbackEndGameDelay > 0f)
            {
                Invoke(nameof(OnDeathAnimationFinished), fallbackEndGameDelay);
            }
        }
        else
        {
            OnDeathAnimationFinished();
        }
    }

    public void OnDeathAnimationFinished()
    {
        if (endGameTriggered)
            return;

        endGameTriggered = true;
        CancelInvoke(nameof(OnDeathAnimationFinished));

        if (endGame != null)
        {
            endGame.OnPlayerDied();
        }
    }
}
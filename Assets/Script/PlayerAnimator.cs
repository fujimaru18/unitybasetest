using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private const string IS_RUNNING = "isRunning";
    private const string IS_DEAD_PARAM = "isDead";
    private const string JUMP_STATE = "metarig_001|Jump";

    private const float TAKEOFF = 12f / 42f;
    private const float LANDING = 26f / 42f;

    [SerializeField] private Player player;

    private Animator animator;
    private bool isDead;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
    }

    private void Update()
    {
        if (isDead || player == null || animator == null)
            return;

        animator.SetBool(IS_RUNNING, player.IsRunning());

        if (player.IsJumping())
        {
            float time = Mathf.Lerp(
                TAKEOFF,
                LANDING,
                player.JumpProgress()
            );

            animator.Play(JUMP_STATE, 0, time);
        }
    }

    public void PlayDeath()
    {
        if (isDead)
            return;

        isDead = true;

        if (animator != null)
        {
            animator.SetBool(IS_RUNNING, false);
            animator.SetBool(IS_DEAD_PARAM, true);
        }
    }
}
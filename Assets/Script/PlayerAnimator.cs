using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private const string IS_RUNNING = "isRunning";
    private const string JUMP_STATE = "metarig_001|Jump"; 

    // Clip dài 42 frame: frame 12 bật lên, frame 26 chạm đất
    private const float TAKEOFF = 12f / 42f;
    private const float LANDING = 26f / 42f;

    [SerializeField] private Player player;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
    }

    private void Update()
    {
        animator.SetBool(IS_RUNNING, player.IsRunning());

        if (player.IsJumping())
        {
            // Frame của animation đi theo độ cao thực tế
            float time = Mathf.Lerp(TAKEOFF, LANDING, player.JumpProgress());
            animator.Play(JUMP_STATE, 0, time);
        }

        animator.SetBool("isInteracting", player.IsInteracting());
        animator.SetBool("isDead", player.IsDead());
    }
}
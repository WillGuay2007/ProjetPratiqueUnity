using UnityEngine;

public class PlayerJumpState : PlayerAbilityState
{

    private int m_amountOfJumpsLeft;
    private float m_customJumpHeight = 0f;
    private bool m_infiniteJumps = false;

    public PlayerJumpState(PlayerController playerController, PlayerStateMachine plrStateMachine, string animBool) : base(playerController, plrStateMachine, animBool)
    {
        m_amountOfJumpsLeft = player.playerData.amountOfJumps;
    }

    public override void Enter()
    {
        base.Enter();
        AudioController.Instance.PlaySound(AudioController.Sounds.PlayerJump);
        float jumpHeight = m_customJumpHeight != 0 ? m_customJumpHeight : player.playerData.jumpVelocity;
        jumpHeight *= player.DirectionController.facingYDirection;
        player.MovementController.SetVelocityY(jumpHeight);
        isAbilityDone = true;
        DecreaseAmountOfJumpsLeft();
        stateMachine.inAirState.SetIsJumping();
    }

    public override void Exit()
    {
        base.Exit();
        m_customJumpHeight = 0;
    }

    public void ToggleInfiniteJumps() => m_infiniteJumps = !m_infiniteJumps;

    public bool CanJump()
    {
        if (m_infiniteJumps) return true;
        return m_amountOfJumpsLeft > 0;
    }

    public void ResetAmoutOfJumpsLeft() => m_amountOfJumpsLeft = player.playerData.amountOfJumps;
    public void DecreaseAmountOfJumpsLeft() => m_amountOfJumpsLeft--;
    public void IncreaseAmountOfJumpsLeft()
    {
        m_amountOfJumpsLeft++;
        Mathf.Clamp(m_amountOfJumpsLeft, 0, player.playerData.amountOfJumps);
    }
    public void SetCustomJumpHeight(float amount) => m_customJumpHeight = amount; //Appeler avant d'entrer dans le jump state
}

using UnityEngine;

public class PlayerClimbState : PlayerTouchWallState
{
    public PlayerClimbState(PlayerController playerController, PlayerStateMachine plrStateMachine, string animBool) : base(playerController, plrStateMachine, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.GravityController.DisablePlayerGravity();
        player.MovementController.ResetVelocity();
    }

    public override void Exit()
    {
        base.Exit();
        player.GravityController.SetDefaultGravityConsideringGravSwap();
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        if (transitioned) return;
        player.MovementController.SetVelocityX(0);
        player.MovementController.SetVelocityY(yInput * player.playerData.wallClimbSpeed);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (transitioned) return;
        if (!grabInput)
        {
            Transition(stateMachine.inAirState);
            return;
        }
        else if (jumpInput)
        {
            if (IsClimbingDown()) ApplyBoostVelocity();
            else
            {
                player.InputController.IgnoreGrabInputForSeconds(player.playerData.GrabInputDeactivationDelayAfterBounce);
                player.InputController.UseJumpInput();
                if (PlayerIsBufferingOppositeXInput())
                {
                    player.MovementController.SetVelocityX(player.playerData.wallBounceXVelocity * -player.DirectionController.facingXDirection);
                }
                Transition(stateMachine.jumpState);
            }
        }
        else if (yInput == 0f)
        {
            Transition(stateMachine.grabState);
            return;
        }
    }

    private bool PlayerIsBufferingOppositeXInput()
    {
        return xInput != 0f && xInput != player.DirectionController.facingXDirection;
    }

    private bool IsClimbingDown()
    {
        return yInput != player.DirectionController.facingYDirection;
    }

    private void ApplyBoostVelocity()
    {
        AudioController.Instance.PlaySound(AudioController.Sounds.WallBoost, 0.2f);
        player.InputController.IgnoreJumpInputForSeconds(0.1f); //Je veut que le buffer reste actif, dont au lieu de remove le jump input, je le delay. Si je l'ignore pas, il se trigger dès la prochaine frame.
        player.InputController.IgnoreGrabInputForSeconds(player.playerData.GrabInputDeactivationDelayAfterBounce);
        stateMachine.inAirState.BlockWallJumpForSeconds(0.25f); //Sinon y'avais un bug que ca jumpais pareil.
        int originalFacing = player.DirectionController.facingXDirection;
        float boostMultiplier = (xInput != originalFacing)
            ? player.playerData.ClimbDownFaceAwayXBoostMultiplier
            : 1f;
        float boostVelocity = player.playerData.ClimbDownXBoost * -originalFacing * boostMultiplier;
        player.DirectionController.FlipX();
        player.MovementController.SetVelocityX(boostVelocity);
        Transition(stateMachine.inAirState);
    }

}

using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;

internal sealed class PlayerAiControlInputLayer : InputLayer
{
	private float ExitHoldDuration = 1f;

	private CharacterInputComponent? InputComponent;

	private TimerHandle? PendingExitTimer;

	internal void Init(CharacterInputComponent inputComponent)
	{
		InputComponent = inputComponent;
		ExitHoldDuration = InputComponent.PlayerAiExitPressedTime;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.PlayerAiControl;
	}

	public override SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (action != CSharpScript.Game.Input.EInputAction.技能1)
		{
			return null;
		}
		InputComponent?.SetPlayerAiExitPressed(pressed: true);
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (action != CSharpScript.Game.Input.EInputAction.技能1)
		{
			return null;
		}
		InputComponent?.SetPlayerAiExitPressed(pressed: false);
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, float time)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (action != CSharpScript.Game.Input.EInputAction.技能1)
		{
			return null;
		}
		CharacterInputComponent? inputComponent = InputComponent;
		if (inputComponent != null && inputComponent.IsPlayerAiExitPressed && time >= ExitHoldDuration && PendingExitTimer == null)
		{
			PendingExitTimer = TimerSystem.Instance.Next((TTimerAction)ExitPlayerAiControl, (Stat)null, (string)null);
		}
		return InputLayer.GetSwallowCommand();
	}

	private void ExitPlayerAiControl(float _)
	{
		PendingExitTimer = null;
		InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.技能1, EInputState.Release);
		if (InputComponent != null)
		{
			InputComponent.SetPlayerAiExitPressed(pressed: false);
			OperationRestrictUtils.Instance.SetOperationRestrictEnableAll();
		}
	}

	public override void Clear()
	{
		TimerHandle? pendingExitTimer = PendingExitTimer;
		if (pendingExitTimer != null)
		{
			pendingExitTimer.Remove();
		}
		PendingExitTimer = null;
		CharacterInputComponent? inputComponent = InputComponent;
		InputComponent = null;
		inputComponent?.OnPlayerAiInputLayerCleared();
	}
}

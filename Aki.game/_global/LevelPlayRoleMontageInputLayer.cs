using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class LevelPlayRoleMontageInputLayer : InputLayer
{
	private static bool IsBlockedAction(EInputAction action)
	{
		byte value = action.Value;
		if ((uint)(value - 1) <= 8u || (uint)(value - 16) <= 1u)
		{
			return true;
		}
		return false;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.LevelPlayRoleMontage;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (!IsBlockedAction(action))
		{
			return null;
		}
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (!IsBlockedAction(action))
		{
			return null;
		}
		return InputLayer.GetSwallowCommand();
	}

	public override bool DispatchPressEvent(EInputAction action, float time)
	{
		return IsBlockedAction(action);
	}

	public override bool BlockAxis(EInputAxis axis)
	{
		if (axis.Value != 3)
		{
			return axis.Value == 4;
		}
		return true;
	}
}

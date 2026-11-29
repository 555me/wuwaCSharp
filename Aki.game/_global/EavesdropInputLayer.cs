using Aki.Game.LevelGamePlay.SceneInteractEavesdrop;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class EavesdropInputLayer : InputLayer
{
	private EInputAction PressedAction = EInputAction.None;

	public override void Clear()
	{
		PressedAction = EInputAction.None;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Eavesdrop;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (action != EInputAction.幻象1)
		{
			return null;
		}
		if (!EavesdropInteractController.Instance.IsEavesdropInteractPointSelected())
		{
			return null;
		}
		PressedAction = action;
		EavesdropInteractController.Instance.TryRequestEavesdropInteractAction();
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (PressedAction != EInputAction.None && action == PressedAction)
		{
			PressedAction = EInputAction.None;
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (PressedAction != EInputAction.None && action == PressedAction)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}
}

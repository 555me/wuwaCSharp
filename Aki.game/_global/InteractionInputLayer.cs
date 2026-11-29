using System;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class InteractionInputLayer : InputLayer
{
	private Func<EInputAction?>? GetTriggerAction;

	private Action? OnPress;

	private Action? OnRelease;

	private EInputAction PressedAction = EInputAction.None;

	public void Init(Func<EInputAction?> getTriggerAction, Action onPress, Action onRelease)
	{
		GetTriggerAction = getTriggerAction;
		OnPress = onPress;
		OnRelease = onRelease;
	}

	public override void Clear()
	{
		GetTriggerAction = null;
		OnPress = null;
		OnRelease = null;
		PressedAction = EInputAction.None;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Interaction;
	}

	private bool Matches(EInputAction action)
	{
		if (action == EInputAction.None)
		{
			return false;
		}
		Func<EInputAction?>? getTriggerAction = GetTriggerAction;
		if (getTriggerAction == null)
		{
			return false;
		}
		return getTriggerAction() == action;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (Matches(action))
		{
			PressedAction = action;
			OnPress?.Invoke();
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (PressedAction != EInputAction.None && action == PressedAction)
		{
			PressedAction = EInputAction.None;
			OnRelease?.Invoke();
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

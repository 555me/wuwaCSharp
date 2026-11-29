using System;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart.Input;

public sealed class EntityPartInteractionInputLayer : InputLayer
{
	private Func<bool>? TryInteract;

	private bool IsInteractPressed;

	public bool IsCapturingInteract => IsInteractPressed;

	public void Init(Func<bool> tryInteract)
	{
		TryInteract = tryInteract;
	}

	public void ResetCapture()
	{
		IsInteractPressed = false;
	}

	public override void Clear()
	{
		TryInteract = null;
		IsInteractPressed = false;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.EntityPartInteraction;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if (action != EInputAction.通用交互)
		{
			return null;
		}
		IsInteractPressed = false;
		Func<bool>? tryInteract = TryInteract;
		if (tryInteract == null || !tryInteract())
		{
			return null;
		}
		IsInteractPressed = true;
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (!IsInteractPressed || !(action == EInputAction.通用交互))
		{
			return null;
		}
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (!IsInteractPressed || action != EInputAction.通用交互)
		{
			return null;
		}
		IsInteractPressed = false;
		return InputLayer.GetSwallowCommand();
	}
}

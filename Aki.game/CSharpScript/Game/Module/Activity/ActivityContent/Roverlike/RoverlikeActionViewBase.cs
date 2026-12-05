using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public abstract class RoverlikeActionViewBase : UiViewBase
{
	protected RoverlikeActionViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeCreateImplementImplement()
	{
		GetActionStack()?.Push(this);
	}

	protected override void OnBeforeDestroyImplement()
	{
		GetActionStack()?.Pop(this);
	}

	protected bool TryInteractAction(Action action)
	{
		return GetActionStack()?.TryAction(this, action) ?? false;
	}

	private RoverlikeActionStack? GetActionStack()
	{
		return RoverlikeModel.Instance?.ActionStack;
	}
}

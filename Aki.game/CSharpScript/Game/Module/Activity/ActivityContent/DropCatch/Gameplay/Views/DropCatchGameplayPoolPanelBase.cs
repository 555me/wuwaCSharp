using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public abstract class DropCatchGameplayPoolPanelBase : UiPanelBase
{
	public Action<DropCatchGameplayPoolPanelBase>? OnRecycle;
}

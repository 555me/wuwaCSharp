using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;

public abstract class BattleViewDynamicUiBase : UiPanelBase
{
	protected virtual bool NeedTick => false;

	public bool CanTick
	{
		get
		{
			if (NeedTick && !WaitToDestroy)
			{
				return !IsDestroyOrDestroying;
			}
			return false;
		}
	}

	public void Tick(float delta)
	{
		if (CanTick)
		{
			OnTick(delta);
		}
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (NeedTick)
		{
			BattleViewDynamicUIController.Instance.RegisterDynamicUITick(this);
			Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] OnBeforeShow 注册 UI Tick", new ReadOnlySpan<(string, object)>(("type", (object)GetType().Name)));
		}
	}

	protected override void OnAfterHide()
	{
		if (NeedTick)
		{
			BattleViewDynamicUIController.Instance.UnregisterDynamicUITick(this);
			Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] OnAfterHide 关闭 UI Tick", new ReadOnlySpan<(string, object)>(("type", (object)GetType().Name)));
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (NeedTick)
		{
			BattleViewDynamicUIController.Instance.UnregisterDynamicUITick(this);
			Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[BattleViewDynamicUI] OnBeforeDestroy 关闭 UI Tick", new ReadOnlySpan<(string, object)>(("type", (object)GetType().Name)));
		}
	}
}

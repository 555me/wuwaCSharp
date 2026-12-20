using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiRenderablePanelBase : UiPanelBase
{
	private bool UseRenderable;

	protected bool CurRenderable = true;

	public bool GetUseRenderable()
	{
		return UseRenderable;
	}

	protected void UseRenderableOnStart()
	{
		if (!UseRenderable)
		{
			UseRenderable = true;
			SetRenderable(visibility: false);
			base.SetUiActive(visibility: true);
		}
	}

	public override void SetUiActive(bool visibility)
	{
		if (!UseRenderable)
		{
			base.SetUiActive(visibility);
		}
		else
		{
			SetRenderable(visibility);
		}
	}

	protected void SetRenderable(bool visibility)
	{
		if (RootItem == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ComponentName", GetType().Name);
			buffer[1] = ("ComponentId", ComponentId);
			instance.Warn((ELogModule)35, (ELogAuthor)17, "SetRenderable时RootItem为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CurRenderable = visibility;
			ULGUIBPLibrary.SetUIRenderable(RootItem, visibility);
		}
	}
}

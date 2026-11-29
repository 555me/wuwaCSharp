using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

public class PinballItemGridComponentBase : UiPanelBase
{
	public Action<PinballItemGridComponentBase, bool>? OnComponentVisibleChanged;

	public void Refresh(params object[] args)
	{
		OnRefresh(args);
	}

	public string GetResourceId()
	{
		return OnGetResourceId() ?? "";
	}

	protected virtual void OnRefresh(params object[] args)
	{
		Log.Instance.Error((ELogModule)293, (ELogAuthor)38, "没有实现 OnRefresh", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
	}

	protected virtual string? OnGetResourceId()
	{
		Log.Instance.Error((ELogModule)293, (ELogAuthor)38, "没有实现 GetResourceId", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
		return null;
	}

	public override void SetActive(bool visibility)
	{
		SetUiActive(visibility);
		OnComponentVisibleChanged?.Invoke(this, visibility);
	}
}

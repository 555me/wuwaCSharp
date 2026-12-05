using System;
using CSharpScript.Game.Ui;

public class SurvivorsRogueCardComponent : UiPanelBase
{
	public Action<SurvivorsRogueCardComponent, bool>? OnComponentVisibleChanged;

	public void Refresh(params object?[] params_)
	{
		OnRefresh(params_);
	}

	public string GetResourceId()
	{
		return OnGetResourceId() ?? "";
	}

	public virtual ECardMountPos GetLayoutLevel()
	{
		return ECardMountPos.Center;
	}

	protected virtual void OnRefresh(params object?[] params_)
	{
		Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "没有实现 OnRefresh", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
	}

	protected virtual string? OnGetResourceId()
	{
		Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "没有实现 GetResourceId", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
		return null;
	}

	public override void SetActive(bool visibility)
	{
		base.SetActive(visibility);
		OnComponentVisibleChanged?.Invoke(this, visibility);
	}
}

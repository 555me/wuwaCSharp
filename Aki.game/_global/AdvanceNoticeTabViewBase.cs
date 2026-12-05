using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class AdvanceNoticeTabViewBase : UiTabViewBase
{
	protected AdvanceNoticeViewModel? ViewModel;

	protected override void OnBeforeCreate()
	{
		ViewModel = Params as AdvanceNoticeViewModel;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
		RefreshView();
	}

	protected void SetTextureWithPath(UUITexture texture, string path)
	{
		bool flag = StringUtils.IsBlank(path);
		((UUIItem)texture).SetUIActive(!flag);
		if (!flag)
		{
			SetTextureByPath(path, texture);
		}
	}

	public void OnSwitchSubTab(int index)
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
		RefreshView();
	}

	protected abstract void RefreshView();
}

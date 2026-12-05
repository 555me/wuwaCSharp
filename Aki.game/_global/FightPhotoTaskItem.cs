using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoTaskItem : GridProxyAbstract<FightPhotoTaskData>
{
	private enum EComponents
	{
		BtnReward,
		TextDoing,
		ItemFinish,
		TextName,
		ScrollReward,
		ItemLockPanel,
		ItemRedDot
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	public Action? OnRewardBtnClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnRewardBtnClickHandler)) };
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(4), CreateRewardItem);
	}

	public override void Refresh(FightPhotoTaskData data, bool isSelected, int gridIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		RewardScroll.RefreshByData(data.RewardList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(data.IsUnclaimed);
		}
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(data.IsUnclaimed);
		GetItem(2).SetUIActive(data.IsFinished);
		((UUIItem)GetText(1)).SetUIActive(data.IsDoing);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TaskName);
	}

	private void OnRewardBtnClickHandler()
	{
		OnRewardBtnClick?.Invoke();
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXuePreheatTaskItem : GridProxyAbstract<FeiXuePreheatTaskData>
{
	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private FeiXuePreheatTaskData? TaskData;

	public Action OnRewardBtnClick = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, OnRewardBtnClick) };
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(4), CreateRewardItem);
	}

	public override void Refresh(FeiXuePreheatTaskData data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		RewardScroll.RefreshByData(data.RewardList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(data.IsUnclaimed);
		GetItem(5).SetUIActive(data.IsUnclaimed);
		((UUIItem)GetSprite(1)).SetUIActive(data.IsFinished);
		((UUIItem)GetText(0)).SetUIActive(data.IsLock || data.IsDoing);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.QuestDesc);
		((UUIItem)GetText(7)).SetUIActive(data.Target != 0);
		GetText(7).SetText($"{data.Current}/{data.Target}", true);
		GetItem(2).SetUIActive(data.IsFinished);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem data) => TaskData.IsFinished
		};
	}
}

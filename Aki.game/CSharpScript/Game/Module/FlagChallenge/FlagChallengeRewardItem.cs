using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeRewardItem : GridProxyAbstract<FlagChallengeTaskData>
{
	private FlagChallengeTaskData? Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? ItemListScrollView;

	private Action<FlagChallengeTaskData>? ReceiveCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnReceiveClick)) };
	}

	protected override void OnStart()
	{
		ItemListScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(5), () => new CommonItemSmallItemGrid());
	}

	protected override void OnBeforeDestroy()
	{
		ReceiveCallback = null;
	}

	public override void Refresh(FlagChallengeTaskData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (Data != null)
		{
			((ULGUIBehaviour)GetButton(0)).GetRootComponent().SetUIActive(false);
			((ULGUIBehaviour)GetButton(7)).GetRootComponent().SetUIActive(data.CanReceiveReward());
			((UUIItem)GetText(1)).SetUIActive(!data.CanReceiveReward() && !data.IsTaskReceived());
			LguiUtil.Instance.SetLocalTextNew(GetText(4), data.GetRewardName());
			GetItem(6).SetUIActive(false);
			GetItem(3).SetUIActive(data.IsTaskReceived());
			((UUIItem)GetSprite(2)).SetUIActive(data.IsTaskReceived());
			GetText(8).SetText(data.GetProgressText(), true);
			ItemListScrollView.RefreshByData(data.GetRewardList());
		}
	}

	public void SetReceiveCallback(Action<FlagChallengeTaskData> callback)
	{
		ReceiveCallback = callback;
	}

	private void OnReceiveClick()
	{
		ReceiveCallback?.Invoke(Data);
	}
}

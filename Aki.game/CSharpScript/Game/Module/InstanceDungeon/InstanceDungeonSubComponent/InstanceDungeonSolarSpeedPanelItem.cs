using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonSolarSpeedPanelItem : UiPanelBase
{
	private enum EChildType
	{
		BtnScoreReward,
		TxtTitle,
		ScoreRedDot,
		TxtProgress
	}

	private IInstanceDungeonSolarSpeedPanelItem? ItemDataHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnScoreReward));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), "BossRushCollectReward");
		if (ItemDataHandle != null && ItemDataHandle.HaveRefresh)
		{
			RefreshItem();
		}
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
	}

	public void RefreshItem()
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new IInstanceDungeonSolarSpeedPanelItem
			{
				HaveRefresh = true
			};
			return;
		}
		SolarSpeedModel instance = SolarSpeedModel.Instance;
		GetItem(2).SetUIActive(instance.HasRewardRedDot);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(3), "parkour_award_2_1", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { instance.CurrentCompletedCount, instance.TotalRewardCount }));
	}

	private void OnClickBtnScoreReward()
	{
		ActivitySolarSpeedController.Instance.HandleOnClickRewardInActivitySubView();
	}

	private void HandleSolarSpeedRewarded()
	{
		RefreshItem();
	}
}

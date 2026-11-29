using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceScoreItem : UiPanelBase
{
	private enum EComponent
	{
		BtnScoreReward,
		TxtScore,
		ScoreRedDot
	}

	private ActivityEntrancePointData? ViewData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnScoreReward));
		BtnBindInfo = list2;
	}

	public void RefreshView(ActivityEntrancePointData? data)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (ViewData != null && ViewData.GetRedDotName().HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(ViewData.GetRedDotName().Value, GetItem(2), ViewData.GetRedDotId());
		}
		ViewData = data;
		if (ViewData != null && ViewData.GetRedDotName().HasValue)
		{
			RedDotController.Instance.BindRedDot(ViewData.GetRedDotName().Value, GetItem(2), null, ViewData.GetRedDotId());
		}
		IActivityRewardViewData rewardData = data.GetRewardData();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(rewardData != null);
		}
		RefreshScore();
	}

	private void RefreshScore()
	{
		string scoreDesc = ViewData.GetScoreDesc();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(scoreDesc, true);
		}
	}

	private void OnClickBtnScoreReward()
	{
		ViewData.GetPointRewardBtnClickCallBack()?.Invoke();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchGamePlayExplainView : UiViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnClose = 1;

		public const int ItemCost = 2;

		public const int TextTarget = 3;

		public const int TextFirstReward = 4;

		public const int TextAgainReward = 5;

		public const int TextEnvironment = 6;

		public const int ItemAgainRewardPanel = 7;

		public const int RewardPanel = 8;
	}

	public FloroRanchGamePlayExplainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnMaskBtnClick));
		num++;
		span2[num] = (1, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		FloroRanchSubDungeonData floroRanchSubDungeonData = currentActivityData.GetFloroRanchSubDungeonData(subInstanceId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Farm_DungeonTarget", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			floroRanchSubDungeonData.GetMaxStage(),
			floroRanchSubDungeonData.GetStageDay()
		}));
		Nullable floroRanchTagConfig = FloroRanchConfig.Instance.GetFloroRanchTagConfig(floroRanchSubDungeonData.TagId);
		if (floroRanchTagConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			FloroRanchTag value = floroRanchTagConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
		if (currentActivityData.ActivityDataType == EFloroRanchActivityDataType.Normal)
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText(floroRanchSubDungeonData.FirstReward.ToString(), true);
			}
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText(floroRanchSubDungeonData.AgainReward.ToString(), true);
			}
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(floroRanchSubDungeonData.AgainReward != 0);
			}
		}
		GetItem(8).SetUIActive(currentActivityData.ActivityDataType == EFloroRanchActivityDataType.Normal);
	}

	protected override void OnStart()
	{
		RegisterTermExplanation();
	}

	protected override void OnBeforeDestroy()
	{
		UnRegisterTermExplanation();
	}

	private void RegisterTermExplanation()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(6),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.FloroRanch,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	private void UnRegisterTermExplanation()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(6));
	}

	private void OnMaskBtnClick()
	{
		CloseMe();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}

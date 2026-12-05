using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class FloroRanchPhaseTargetView : UiViewBase
{
	private class EComponents
	{
		public const int TextureTitleBg = 0;

		public const int TextTitle = 1;

		public const int TextDescription = 2;

		public const int TextDayNum = 3;

		public const int TextTarget = 4;

		public const int TextReward = 5;

		public const int BtnSure = 6;

		public const int EndlessTitleItem = 7;
	}

	private Func<UniTask>? CloseCallback;

	public FloroRanchPhaseTargetView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickSureBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchPhaseTargetViewParam floroRanchPhaseTargetViewParam = (FloroRanchPhaseTargetViewParam)OpenParam;
		FloroRanchStageStart stageStartData = floroRanchPhaseTargetViewParam.StageStartData;
		CloseCallback = floroRanchPhaseTargetViewParam.CloseCallback;
		FloroRanchGamePlayModel.Instance.SetStageTarget(stageStartData.Target);
		int curStage = FloroRanchGamePlayModel.Instance.CurStage;
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
			int maxStage = currentActivityData.GetFloroRanchSubDungeonData(subInstanceId).GetMaxStage();
			bool isEndlessMode = FloroRanchGamePlayModel.Instance.IsEndlessMode;
			UUIText text = GetText(1);
			if (isEndlessMode)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "FloroRanchStageTarget2", new _003C_003Ez__ReadOnlySingleElementList<object>(curStage));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "FloroRanchStageTarget", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curStage, maxStage }));
			}
			bool flag = isEndlessMode;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(isEndlessMode);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "FloroRanchDayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(stageStartData.DayCount));
			string coinText = FloroRanchModel.Instance.GetCoinText(stageStartData.Target);
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText(coinText, true);
			}
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText(stageStartData.Reward.ToString(), true);
			}
		}
	}

	private void OnClickSureBtn()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		CloseMe();
		if (CloseCallback != null)
		{
			CloseCallback();
		}
	}
}

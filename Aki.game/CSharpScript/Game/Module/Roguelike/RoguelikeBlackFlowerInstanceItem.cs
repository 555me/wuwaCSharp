using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBlackFlowerInstanceItem : UiPanelBase
{
	private class EItemComponentDefine
	{
		public const int TxtTitle = 0;

		public const int TxtContent = 1;

		public const int BtnHelp = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHelp));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		RefreshHandle();
	}

	private void OnClickHelp()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		if (paramConfigBySeasonId.HasValue)
		{
			RoguelikeBlackFlowerOpenParam roguelikeBlackFlowerOpenParam = new RoguelikeBlackFlowerOpenParam();
			RogueParam value = paramConfigBySeasonId.Value;
			roguelikeBlackFlowerOpenParam.DropId = value.BlackFlowerDropId;
			UiManager.Instance.OpenView(EUiViewName.RoguelikeBlackFlowerPreviewView, roguelikeBlackFlowerOpenParam);
		}
	}

	private void RefreshHandle()
	{
		ActivityRogueData currentActivityData = ActivityRogueController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			int num = currentActivityData.SeasonData.BlackFlowerMaxCount - currentActivityData.SeasonData.BlackFlowerUseCount;
			RogueSeasonData? seasonData = currentActivityData.SeasonData;
			int num2 = ((seasonData != null) ? seasonData.BlackFlowerMaxCount : 0);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "InstanceDungeon_BlackFlowerTitle");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Rogue_MemoryPlace_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num.ToString(),
				num2.ToString()
			}));
		}
	}
}

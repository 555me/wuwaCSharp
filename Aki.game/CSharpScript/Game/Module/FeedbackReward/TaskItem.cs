using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FeedbackReward;

internal class TaskItem : GridProxyAbstract<int>
{
	private enum ETaskItem
	{
		HelpBtn,
		TitleText,
		DesText,
		BarSprite,
		CurrentCountText,
		TargetText,
		FinishItem
	}

	private int HelpId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickHelpBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Nullable givebackTaskById = FeedbackRewardConfig.Instance.GetGivebackTaskById(data);
		if (givebackTaskById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			GivebackTask value = givebackTaskById.Value;
			instance.SetLocalTextNew(text, value.TaskName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			value = givebackTaskById.Value;
			instance2.SetLocalTextNew(text2, value.TaskDes);
			int feedbackTaskCurrentPoint = FeedbackRewardModel.Instance.GetFeedbackTaskCurrentPoint(data);
			GetText(4).SetText(feedbackTaskCurrentPoint.ToString(), true);
			UUIText? text3 = GetText(5);
			value = givebackTaskById.Value;
			text3.SetText("/" + value.MaxScore, true);
			UUISprite? sprite = GetSprite(3);
			float num = feedbackTaskCurrentPoint;
			value = givebackTaskById.Value;
			sprite.SetFillAmount(num / (float)value.MaxScore);
			UUIItem? item = GetItem(6);
			int num2 = feedbackTaskCurrentPoint;
			value = givebackTaskById.Value;
			item.SetUIActive(num2 >= value.MaxScore);
			value = givebackTaskById.Value;
			HelpId = value.HelpBtn;
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(HelpId > 0);
		}
	}

	private void OnClickHelpBtn()
	{
		if (HelpId != 0)
		{
			HelpController.Instance.OpenHelpById(HelpId);
		}
	}
}

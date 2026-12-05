using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskScrollItem : GridProxyAbstract<CyberPunkTaskData>
{
	private static class EComponentDefine
	{
		public const int GotoBTn = 0;

		public const int TxtDoing = 1;

		public const int FinishState = 2;

		public const int FinishItemState = 3;

		public const int TxtName = 4;

		public const int SvItem = 5;

		public const int RedPoint = 6;

		public const int GetBtn = 7;

		public const int TxtNum = 8;
	}

	private CyberPunkTaskData? TaskData;

	private List<string> SkipParam = new List<string>();

	private int SkipCondition;

	private string HintText = "";

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private ButtonItem? RewardButton;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickGotoBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreatePropItem);
		}
		RewardButton = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(7)).RootUIComp));
		RewardButton.SetFunction(OnClickGetBtn);
	}

	public override void Refresh(CyberPunkTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		Nullable edgeRunnerRewardConfigById = CyberPunkConfig.Instance.GetEdgeRunnerRewardConfigById(data.Id);
		if (edgeRunnerRewardConfigById.HasValue)
		{
			EdgeRunnerReward value = edgeRunnerRewardConfigById.Value;
			SkipParam = new List<string>(value.SkipParamIter());
			value = edgeRunnerRewardConfigById.Value;
			SkipCondition = value.SkipCondition;
			value = edgeRunnerRewardConfigById.Value;
			HintText = value.HintText ?? "";
			RewardScrollView?.RefreshByData(data.RewardList);
			RefreshText(data);
			ConditionTaskState status = data.Status;
			value = edgeRunnerRewardConfigById.Value;
			RefreshState(status, value.SkipType);
		}
	}

	public override object GetKey(CyberPunkTaskData data, int displayIndex)
	{
		return data.Id;
	}

	public void ResetScroll()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(1f);
		}
	}

	private void RefreshText(CyberPunkTaskData data)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(ConfigMultiTextLang.GetLocalTextNew(data.QuestName, (string)null) ?? "", true);
		}
		string progressText = data.GetProgressText();
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			text2.SetText(GetProgressRichText(progressText), true);
		}
	}

	private string GetProgressRichText(string progressText)
	{
		string[] array = progressText.Split('/');
		if (array.Length != 2)
		{
			return progressText;
		}
		string text = array[0];
		string text2 = array[1];
		int num = int.Parse(text);
		int num2 = int.Parse(text2);
		string value = ((num == num2) ? EProgressTextColorHelper.ToColorString(EProgressTextColor.InProgress) : EProgressTextColorHelper.ToColorString(EProgressTextColor.Zero));
		return $"<color=#{value}>{text}</color>/{text2}";
	}

	private void RefreshState(ConditionTaskState taskStatus, int skipType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)taskStatus == 1;
		bool uIActive = (int)taskStatus == 2;
		bool flag2 = (int)taskStatus == 0;
		bool flag3 = skipType > 0;
		bool flag4 = SkipParam.Count > 0;
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2 & flag3 & flag4);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag2 && (!flag3 || !flag4));
		}
		UUIButtonComponent? button2 = GetButton(7);
		Nullable val = ((button2 != null) ? new Nullable(((ULGUIBehaviour)button2).RootUIComp) : ((Nullable)null));
		if (val.HasValue)
		{
			val.GetValueOrDefault().Get().SetUIActive(flag);
		}
		RewardButton?.SetEnableClick(flag);
		RewardButton?.SetRedDotVisible(bVisible: false);
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Invalid comparison between Unknown and I4
				CyberPunkTaskData? taskData = TaskData;
				return taskData != null && (int)taskData.Status == 2;
			}
		};
	}

	private void OnClickGetBtn(int _)
	{
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			List<int> claimableTaskIds = currentActivityData.GetClaimableTaskIds();
			if (claimableTaskIds.Count != 0)
			{
				CyberPunkController.Instance.RequestTaskReward(claimableTaskIds.ToArray());
			}
		}
	}

	private void OnClickGotoBtn()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (SkipCondition > 0)
		{
			CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
			if (currentActivityData == null || !currentActivityData.IsFunctionUnlocked(SkipCondition))
			{
				if (!string.IsNullOrEmpty(HintText))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId(HintText);
				}
				return;
			}
		}
		if (SkipParam.Count != 0 && int.TryParse(SkipParam[0], out var result) && result > 0)
		{
			Nullable val = SkipInterfaceConfig.Instance?.GetAccessPathConfig(result);
			if (val.HasValue)
			{
				AccessPath value = val.Value;
				int id = value.Id;
				value = val.Value;
				SkipTaskManager.RunByConfigId(id, value.Val1);
			}
		}
	}
}

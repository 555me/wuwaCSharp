using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskSliderItem : GridProxyAbstract<CyberPunkTaskData>
{
	private static class EComponentDefine
	{
		public const int PropItem = 0;

		public const int TxtName = 1;

		public const int TxtDesc = 2;

		public const int TxtValue = 3;

		public const int ExpBarFill = 4;

		public const int TxtDoing = 5;

		public const int GetBtn = 6;

		public const int FinishState = 7;

		public const int RedPoint = 8;
	}

	private CyberPunkTaskData? TaskData;

	private Action<int>? OnClaimCallback;

	private CommonItemSmallItemGrid? RewardItemGrid;

	private int CurrentItemId;

	public int GetCurrentItemId()
	{
		return CurrentItemId;
	}

	public void SetOnClaim(Action<int> callback)
	{
		OnClaimCallback = callback;
	}

	public override void Refresh(CyberPunkTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		Nullable edgeRunnerScoreRewardConfigById = CyberPunkConfig.Instance.GetEdgeRunnerScoreRewardConfigById(data.Id);
		if (edgeRunnerScoreRewardConfigById.HasValue)
		{
			EdgeRunnerScoreReward value = edgeRunnerScoreRewardConfigById.Value;
			RefreshProgress(value.Score, data.Current);
			value = edgeRunnerScoreRewardConfigById.Value;
			RefreshRewardItem(value.DropId);
			RefreshState(data.Status);
		}
	}

	public override object GetKey(CyberPunkTaskData data, int displayIndex)
	{
		return data.Id;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickGetBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(0);
		if (item != null)
		{
			RewardItemGrid = new CommonItemSmallItemGrid();
			RewardItemGrid.Initialize(((UActorComponent)item).GetOwner());
			RewardItemGrid.SetAllowClickBack(isAllow: true);
		}
	}

	private void RefreshProgress(int targetScore, int currentValue)
	{
		float fillAmount = Math.Min((float)currentValue / (float)targetScore, 1f);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText($"{Math.Min(currentValue, targetScore)}/{targetScore}", true);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private void RefreshRewardItem(int dropId)
	{
		if (dropId <= 0)
		{
			return;
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		if (dropPackagePreviewItemList == null || dropPackagePreviewItemList.Count == 0)
		{
			return;
		}
		int num = (CurrentItemId = dropPackagePreviewItemList[0].ItemData.ItemId);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData != null)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew(ECyberPunkTextIdHelper.ToTextId(ECyberPunkTextId.REWARD), (string)null) ?? "";
			string newValue = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null) ?? "";
			string text2 = text.Replace("{0}", newValue);
			UUIText text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(text2, true);
			}
		}
		RewardItemGrid?.RefreshByConfigId(num);
	}

	private void RefreshState(ConditionTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = (int)status == 0;
		bool uIActive2 = (int)status == 1;
		bool uIActive3 = (int)status == 2;
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive2);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive3);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}

	private void OnClickGetBtn()
	{
		if (TaskData != null && OnClaimCallback != null)
		{
			OnClaimCallback(TaskData.Id);
		}
	}
}

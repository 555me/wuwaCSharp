using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerSeasonTaskItem : SyncGridProxyAbstract<ActivityTaskData>
{
	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private int CycleId;

	public Action? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnGetBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(ActivityTaskData data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		Nullable seasonTaskRewardConfig = WheelTowerConfig.Instance.GetSeasonTaskRewardConfig(data.Id);
		if (!seasonTaskRewardConfig.HasValue)
		{
			return;
		}
		RewardConfig instance = RewardConfig.Instance;
		NewTowerSeasonAward value = seasonTaskRewardConfig.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
		RewardLayout?.RefreshByData(dropPackagePreviewItemList);
		string text = StringUtils.Format("({0}/{1})", new string[2]
		{
			data.Current.ToString(),
			data.Target.ToString()
		});
		value = seasonTaskRewardConfig.Value;
		SetSpriteByPath(value.ShineIcon, GetSprite(3), setSize: false);
		value = seasonTaskRewardConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(4));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(0);
		value = seasonTaskRewardConfig.Value;
		instance2.SetLocalTextNew(text2, value.Name);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(1);
		value = seasonTaskRewardConfig.Value;
		instance3.SetLocalTextNew(text3, value.Desc);
		UUIText? text4 = GetText(2);
		if (text4 != null)
		{
			text4.SetText(text, true);
		}
		UUIText? text5 = GetText(9);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(data.Status == EActivityTaskState.Active);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(data.Status == EActivityTaskState.FinishedAndUnclaimed);
			}
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(data.Status == EActivityTaskState.FinishedAndClaimed);
		}
		value = seasonTaskRewardConfig.Value;
		CycleId = value.CycleId;
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "WheelTower_SeasonTask_Doing");
		if (CycleId > 0)
		{
			UUITexture? texture = GetTexture(5);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			string cycleEndRemainTime = WheelTowerModel.Instance.GetCycleEndRemainTime();
			if (!string.IsNullOrEmpty(cycleEndRemainTime))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), "WheelTower_SeasonTask_ResetTime", new _003C_003Ez__ReadOnlySingleElementList<object>(cycleEndRemainTime));
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(5);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
	}

	public void OnTick()
	{
		if (CycleId > 0)
		{
			string cycleEndRemainTime = WheelTowerModel.Instance.GetCycleEndRemainTime();
			if (string.IsNullOrEmpty(cycleEndRemainTime))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), "WheelTower_SeasonTask_Doing");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), "WheelTower_SeasonTask_ResetTime", new _003C_003Ez__ReadOnlySingleElementList<object>(cycleEndRemainTime));
			}
		}
	}

	private void OnGetBtnClick()
	{
		OnClickToGet?.Invoke();
	}
}

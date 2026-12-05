using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonGrid : UiPanelBase
{
	private static class EChildCom
	{
		public const int TextName = 0;

		public const int TextRecommendLevel = 1;

		public const int ToggleClick = 2;

		public const int UIItemLock = 3;

		public const int UIItemTitle = 4;

		public const int TextTitle = 5;

		public const int UIItemFrequency = 6;

		public const int UIItemTime = 7;

		public const int TextFrequency = 8;

		public const int TextTime = 9;

		public const int UIItemFinish = 10;
	}

	private readonly int InstanceId;

	private Action<int> ClickCallbackInternal;

	public Action<int> ClickCallback
	{
		get
		{
			return ClickCallbackInternal;
		}
		set
		{
			ClickCallbackInternal = value;
		}
	}

	public InstanceDungeonGrid(int id, UUIItem uiItem)
	{
		InstanceId = id;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toState == 1)
		{
			ClickCallbackInternal(InstanceId);
		}
	}

	protected override void OnStart()
	{
		GetItem(4).SetUIActive(false);
		UUIText text = GetText(1);
		UUIItem item = GetItem(10);
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(InstanceId))
		{
			((UUIItem)text).SetUIActive(false);
			item.SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(true);
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void ShowTitle(int titleId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(true);
		Nullable titleConfig = InstanceDungeonConfig.Instance.GetTitleConfig(titleId);
		if (titleConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(5);
			InstanceDungeonTitle value = titleConfig.Value;
			instance.SetLocalTextNew(text, value.CommonText);
		}
		InstanceDungeon value2 = InstanceDungeonConfig.Instance.GetConfig(InstanceId).Value;
		int enterControlId = value2.EnterControlId;
		InstanceDungeonData instanceData = InstanceDungeonEntranceModel.Instance.GetInstanceData(enterControlId);
		if (instanceData != null)
		{
			_ = instanceData.LimitChallengedTimes;
			GetItem(6).SetUIActive(true);
			((UUIItem)GetText(8)).SetUIActive(true);
			GetText(8).SetText(instanceData.LeftChallengedTimes + "/" + instanceData.LimitChallengedTimes, true);
		}
		else
		{
			GetItem(6).SetUIActive(false);
			((UUIItem)GetText(8)).SetUIActive(false);
		}
		long num = InstanceDungeonEntranceModel.Instance.GetInstanceResetTime(InstanceId).GetValueOrDefault();
		if (num <= 0)
		{
			num = InstanceDungeonEntranceModel.Instance.EntranceEndTime;
		}
		double num2 = (double)num - TimeUtil.Instance.GetServerTime();
		if (num > 0 && num2 > 0.0)
		{
			GetItem(7).SetUIActive(true);
			IRemainTime val = TimeUtil.Instance.CalculateRemainingTime(num2, (ETimeType)1);
			LguiUtil.Instance.SetLocalText(GetText(9), val.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.TimeValue));
		}
		else
		{
			GetItem(7).SetUIActive(false);
		}
	}

	public void SetSelected(bool value, bool ignoreAnim = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!ignoreAnim)
		{
			GetExtendToggle(2).SetToggleState((EToggleState)(value ? 1 : 0), false, false, false);
		}
		else
		{
			GetExtendToggle(2).SetToggleStateForce((EToggleState)(value ? 1 : 0), false, true, false);
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		SetSelected(value: false, fireEvent);
	}

	public void Refresh()
	{
		UpdateView(InstanceId);
	}

	public void UpdateView(int instanceId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId == 0)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)16, "副本格子视图刷新失败，instanceId非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIText? text = GetText(0);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		text.ShowTextNew(value.MapName);
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
		LguiUtil.Instance.SetLocalText(GetText(1), "InstanceDungeonRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(recommendLevel));
		GetItem(3).SetUIActive(!InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instanceId));
	}
}

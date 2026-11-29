using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchRaceCardItem : GridProxyAbstract<FloroRanchRaceData>
{
	private class EComponents
	{
		public const int SpriteSelected = 0;

		public const int ItemFixedPanel = 1;

		public const int ItemOptionPanel = 2;

		public const int TextureIcon = 3;

		public const int TextName = 4;

		public const int TextDescription = 5;

		public const int ItemLockPanel = 6;

		public const int TextLock = 7;

		public const int ItemRedDot = 8;

		public const int ToggleRoot = 9;

		public const int ItemEquippedPanel = 10;
	}

	private FloroRanchRaceData? RaceData;

	public EFloroRanchActivityDataType ActivityDataType;

	public Func<int, bool>? IsFixedRace;

	public Action<int>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(FloroRanchRaceData data, bool isSelected, int gridIndex)
	{
		RaceData = data;
		SetTextureByPath(data.Icon, GetTexture(3));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.GetRaceName());
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.GetDesc());
		GetText(5).bBestFit = false;
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(ActivityDataType);
		bool flag = IsFixedRace(data.Id);
		bool flag2 = !activityData.IsRaceUnlocked(data.Id);
		GetItem(1).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag & flag2);
		GetItem(10).SetUIActive(false);
		if (flag)
		{
			SetToggleState(state: true);
		}
		GetItem(8).SetUIActive(false);
		if (flag2)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(activityData.GetRaceConditionId(data.Id));
			LguiUtil.Instance.SetLocalTextNew(GetText(7), conditionGroupHintText);
		}
		else if (ActivityDataType == EFloroRanchActivityDataType.Normal && !(LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FloroRanchRaceRedDot) ?? new HashSet<int>()).Contains(data.Id))
		{
			GetItem(8).SetUIActive(true);
		}
	}

	private void OnClickToggle(EToggleState _)
	{
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(ActivityDataType);
		if (ActivityDataType == EFloroRanchActivityDataType.Normal)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FloroRanchRaceRedDot) ?? new HashSet<int>();
			if (activityData.IsRaceUnlocked(RaceData.Id) && !hashSet.Contains(RaceData.Id))
			{
				hashSet.Add(RaceData.Id);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchRaceRedDot, hashSet);
			}
		}
		GetItem(8).SetUIActive(false);
		Func<int, bool>? isFixedRace = IsFixedRace;
		if (isFixedRace != null && isFixedRace(RaceData.Id))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FarmCannotBeModified");
			SetToggleState(state: true);
		}
		else if (!activityData.IsRaceUnlocked(RaceData.Id))
		{
			SetToggleState(state: false);
		}
		else if (OnToggleCallBack != null)
		{
			OnToggleCallBack(RaceData.Id);
		}
	}

	public override object GetKey(FloroRanchRaceData data, int displayIndex)
	{
		return data.Id;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(9).SetToggleState(val, false, false, false);
	}

	public void SetEquippedPanelVisible(bool isShow)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}
}

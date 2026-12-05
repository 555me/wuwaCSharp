using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootCardItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int TxtStarLabel = 1;

		public const int TexIcon = 2;

		public const int TexIconMask = 3;

		public const int StarLayout = 4;

		public const int StarItem = 5;

		public const int TxtEffect = 6;

		public const int TxtLockInfo = 7;

		public const int PnlUpgrade = 8;

		public const int TxtTips = 9;

		public const int TxtUpgradeCond = 10;

		public const int PnlMax = 11;
	}

	private GenericLayout<RoverlikeLootStarItem, bool>? StarLayout;

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance?.GetCurrentActivityData();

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
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(4);
		Func<RoverlikeLootStarItem> gridProxyCreateFunction = CreateStarItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		StarLayout = new GenericLayout<RoverlikeLootStarItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh(RoverlikeLootGainEntry entry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable lootConfig = RoverlikeConfig.Instance.GetLootConfig(entry.ConfigId);
		if (lootConfig.HasValue)
		{
			RoverRogueLoot value = lootConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			bool unlocked = ActivityData?.IsLootUnlocked(entry.ConfigId) ?? false;
			RefreshTips(unlocked);
			if (entry.Unlock)
			{
				RefreshUnlocked(entry, lootConfig.Value);
			}
			else
			{
				RefreshLocked(entry, lootConfig.Value);
			}
		}
	}

	public void ResetView()
	{
		StarLayout?.RefreshByData(new List<bool>());
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIText? text = GetText(7);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshTips(bool unlocked)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(9), unlocked ? "RoverRogue_LootUpgradeText" : "RoverRogue_LootUnlockText");
	}

	private void RefreshUnlocked(RoverlikeLootGainEntry entry, RoverRogueLoot config)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), config.Name);
		var (textStringId, args) = GetLevelDesc(config, entry.LootLv);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId, args);
		UUIText? text = GetText(7);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		RefreshStars(entry.LootLv, config.MaxLevel);
		bool flag = entry.LootLv >= config.MaxLevel;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (!flag)
		{
			int num = entry.LootLv - 1;
			int num2 = ((num >= 0 && num < config.RoomPassedRequiredLength) ? config.RoomPassedRequired(num) : 0);
			int num3 = Math.Max(0, num2 - entry.LootRoomPassedCounter);
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "RoverRogue_LootUpGradeCondition", new _003C_003Ez__ReadOnlySingleElementList<object>(num3));
		}
	}

	private void RefreshLocked(RoverlikeLootGainEntry entry, RoverRogueLoot config)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), config.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "RoverRogue_LootUnlockDesc");
		int outGameUnlockConditionId = config.OutGameUnlockConditionId;
		UUIText text = GetText(10);
		if (outGameUnlockConditionId > 0)
		{
			string text2 = ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(outGameUnlockConditionId) ?? "", (string)null) ?? "";
			string text3 = ((entry.Target > 0) ? StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RoverRogueLoot_UnlockProgressShow", (string)null) ?? "", new string[2]
			{
				entry.Progress.ToString(),
				entry.Target.ToString()
			}) : "");
			if (text != null)
			{
				text.SetText(text2 + text3, true);
			}
		}
		RefreshStars(0, config.MaxLevel);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void RefreshStars(int level, int maxLevel)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < maxLevel; i++)
		{
			list.Add(i < level);
		}
		StarLayout.RefreshByData(list);
	}

	private (string desc, int[] descParams) GetLevelDesc(RoverRogueLoot config, int lootLv)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int num = ((lootLv - 1 > 0) ? (lootLv - 1) : 0);
		string item = ((num < config.LevelDescLength) ? config.LevelDesc(num) : "");
		int[] item2;
		if (num < config.LevelDescParamsLength)
		{
			Nullable val = config.LevelDescParams(num);
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				IntArray valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.GetArrayIntArray();
			}
			if (obj == null)
			{
				obj = Array.Empty<int>();
			}
			item2 = (int[])obj;
		}
		else
		{
			item2 = Array.Empty<int>();
		}
		return (desc: item, descParams: item2);
	}

	private RoverlikeLootStarItem CreateStarItem()
	{
		return new RoverlikeLootStarItem();
	}
}

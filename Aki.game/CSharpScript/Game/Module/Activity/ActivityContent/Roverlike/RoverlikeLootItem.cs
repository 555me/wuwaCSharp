using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootItem : RoverlikeMultiUseGridProxyAbstract<RoverlikeLootGainEntry>
{
	private class EComponents
	{
		public const int TogCommon = 0;

		public const int TexIcon = 1;

		public const int StarLayout = 2;

		public const int StarItem = 3;

		public const int TxtName = 4;

		public const int ItemTagNew = 5;

		public const int PnlLock = 6;

		public const int PnlEquipment = 7;
	}

	private GenericLayout<RoverlikeLootStarItem, bool>? StarLayout;

	private RoverlikeLootGainEntry? CurrentData;

	private Action<RoverlikeLootGainEntry>? OnItemSelect;

	public Func<RoverlikeLootGainEntry, bool>? GetHasRedDot;

	public void BindOnItemSelect(Action<RoverlikeLootGainEntry> callback)
	{
		OnItemSelect = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogCommonStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(RoverlikeLootGainEntry data, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable lootConfig = RoverlikeConfig.Instance.GetLootConfig(data.ConfigId);
		if (!lootConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		RoverRogueLoot value = lootConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = lootConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!data.Unlock);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(data.Unlock && data.IsEquipped);
		}
		bool uIActive = GetHasRedDot?.Invoke(data) ?? false;
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		List<bool> list = new List<bool>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = lootConfig.Value;
			if (num2 >= value.MaxLevel)
			{
				break;
			}
			list.Add(num < data.LootLv);
			num++;
		}
		StarLayout.RefreshByData(list);
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnTogCommonStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentData != null)
		{
			OnItemSelect?.Invoke(CurrentData);
		}
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<RoverlikeLootStarItem> gridProxyCreateFunction = CreateStarItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		StarLayout = new GenericLayout<RoverlikeLootStarItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private RoverlikeLootStarItem CreateStarItem()
	{
		return new RoverlikeLootStarItem();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class VersionSignRewardItem : SignRewardItemBase
{
	private class EVersionSignItemComponents
	{
		public const int Button = 0;

		public const int PanelReceived = 1;

		public const int PanelDone = 2;

		public const int TextState = 3;

		public const int ItemGrid = 4;

		public const int TextIndex = 5;

		public const int SpriteLight = 6;
	}

	private SmallItemGrid? Grid;

	private int ConfigId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Grid = new SmallItemGrid();
		Grid.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		Grid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		Grid.BindOnExtendToggleClicked(OnRewardItemClicked);
	}

	public override void RefreshByData(OneItemConfig data, SignState state, int index)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		ConfigId = data.ItemId;
		SetDayText(index + 1);
		bool uIActive = (int)state == 2;
		bool uIActive2 = (CanGetReward = (int)state == 1);
		SetStateText(GetRewardStateTextId(state));
		GetItem(1).SetUIActive(uIActive2);
		GetItem(2).SetUIActive(uIActive);
		RefreshGrid(data, state);
	}

	private void SetDayText(int day)
	{
		GetText(5).SetText("0" + day, true);
	}

	private void SetStateText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId);
	}

	private void RefreshGrid(OneItemConfig data, SignState state)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		int count = data.Count;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId);
		int num = InventoryConfig.Instance.GetItemConfigData(ConfigId)?.QualityId ?? 1;
		bool value = (int)state == 1;
		bool value2 = (int)state == 0;
		bool value3 = (int)state == 2;
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data
			};
			RoleInfo value4 = roleConfig.Value;
			characterSmallItemGrid.ElementId = value4.ElementId;
			characterSmallItemGrid.ItemConfigId = ConfigId;
			characterSmallItemGrid.BottomText = count.ToString();
			value4 = roleConfig.Value;
			characterSmallItemGrid.QualityId = value4.QualityId;
			characterSmallItemGrid.IsReceivableVisible = value;
			characterSmallItemGrid.IsLockVisible = value2;
			characterSmallItemGrid.IsReceivedVisible = value3;
			CharacterSmallItemGrid parameters3 = characterSmallItemGrid;
			Grid.Apply(parameters3);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = count.ToString(),
				IsReceivableVisible = value,
				IsLockVisible = value2,
				IsReceivedVisible = value3
			};
			Grid.Apply(parameters2);
			break;
		}
		default:
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				QualityId = num,
				BottomText = count.ToString(),
				IsReceivableVisible = value,
				IsLockVisible = value2,
				IsReceivedVisible = value3
			};
			Grid.Apply(parameters);
			break;
		}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(num == 5);
		}
	}

	private void OnRewardItemClicked(MediumItemGridExtendCallback _)
	{
		if (CanGetReward)
		{
			OnClickToGet?.Invoke(Index);
		}
		else
		{
			ActivitySevenDaySignDefine.OpenSignActivityRewardPreviewWhenLocked(ConfigId);
		}
	}
}

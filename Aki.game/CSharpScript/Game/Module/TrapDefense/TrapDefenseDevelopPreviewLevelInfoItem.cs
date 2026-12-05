using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseDevelopPreviewLevelInfoItem : GridProxyAbstract<ITrapDefenseDevelopPreviewLevelInfo>
{
	private class EDetailInfo
	{
		public const int ArtTxt = 0;

		public const int PanelBranchLayout = 1;

		public const int BranchDescItem = 2;

		public const int PanelCurLevelLayout = 3;

		public const int PanelSelectState = 4;

		public const int SpriteUnSelectBg = 5;

		public const int PanelAlpha = 6;
	}

	protected ITrapDefenseDevelopPreviewLevelInfo? Data;

	protected GenericLayout<TrapDefenseDevelopPreviewLevelBranchItem, ITrapDefenseDevelopPreviewLevelInfo>? Layout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<TrapDefenseDevelopPreviewLevelBranchItem, ITrapDefenseDevelopPreviewLevelInfo>((UUILayoutBase)(object)GetVerticalLayout(1), CreateItem);
	}

	protected override void OnBeforeDestroy()
	{
		Layout = null;
	}

	public override void Refresh(ITrapDefenseDevelopPreviewLevelInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		int id = data.Id;
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetAlpha(data.IsCurLevel ? 1f : 0.75f);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsCurLevel);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsCurLevel);
		}
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText((trapDefenseMachineIdInfo.Level >= 10) ? trapDefenseMachineIdInfo.Level.ToString() : $"0{trapDefenseMachineIdInfo.Level}");
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(data.IsCurLevel);
		}
		RefreshData();
	}

	protected void RefreshData()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(Data.Id);
		bool flag = false;
		int num = 0;
		if (trapDefenseMachineIdInfo.MachineType == ETrapDefenseMachineType.Building)
		{
			Nullable buildingById = TrapDefenseConfig.Instance.GetBuildingById(Data.Id);
			TrapDefenseConfig instance = TrapDefenseConfig.Instance;
			TrapDefenseBuilding value = buildingById.Value;
			Nullable buildingTypeById = instance.GetBuildingTypeById(value.BuildingType);
			TrapDefenseBuildingType value2 = buildingTypeById.Value;
			int maxLevel = value2.MaxLevel;
			flag = trapDefenseMachineIdInfo.Level == maxLevel;
			value2 = buildingTypeById.Value;
			num = value2.BranchCount;
		}
		else
		{
			Nullable auxiliaryById = TrapDefenseConfig.Instance.GetAuxiliaryById(Data.Id);
			TrapDefenseConfig instance2 = TrapDefenseConfig.Instance;
			TrapDefenseAuxiliary value3 = auxiliaryById.Value;
			Nullable auxiliaryTypeById = instance2.GetAuxiliaryTypeById(value3.AuxiliaryType);
			TrapDefenseAuxiliaryType value4 = auxiliaryTypeById.Value;
			int maxLevel2 = value4.MaxLevel;
			value4 = auxiliaryTypeById.Value;
			num = value4.BranchCount;
			flag = trapDefenseMachineIdInfo.Level == maxLevel2;
		}
		if (flag && num > 1)
		{
			List<ITrapDefenseDevelopPreviewLevelInfo> list = new List<ITrapDefenseDevelopPreviewLevelInfo>();
			for (int i = 0; i <= num; i++)
			{
				ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
				{
					MachineType = trapDefenseMachineIdInfo.MachineType,
					DataType = trapDefenseMachineIdInfo.DataType,
					Level = trapDefenseMachineIdInfo.Level,
					Branch = i
				};
				int num2 = TrapDefenseModel.Instance.ComposeMachineId(info);
				bool flag2 = Data.IsCurLevel && num2 != Data.Id && i != 0;
				ITrapDefenseDevelopPreviewLevelInfo item = new TrapDefenseDevelopPreviewLevelInfo
				{
					Id = num2,
					IsCurLevel = ((i == 0 || num2 == Data.Id) && Data.IsCurLevel),
					NeedAlpha = (flag2 ? new bool?(true) : ((bool?)null))
				};
				list.Add(item);
			}
			Layout.RefreshByData(list, null, playGridAnim: true);
		}
		else
		{
			Layout.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<ITrapDefenseDevelopPreviewLevelInfo>(Data), null, playGridAnim: true);
		}
	}

	private TrapDefenseDevelopPreviewLevelBranchItem CreateItem()
	{
		return new TrapDefenseDevelopPreviewLevelBranchItem();
	}
}

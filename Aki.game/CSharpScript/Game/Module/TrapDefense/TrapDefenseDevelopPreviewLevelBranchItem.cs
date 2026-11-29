using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseDevelopPreviewLevelBranchItem : GridProxyAbstract<ITrapDefenseDevelopPreviewLevelInfo>
{
	private class EBranch
	{
		public const int PanelTitleLayout = 0;

		public const int TxtBranch = 1;

		public const int TxtDesc = 2;

		public const int Arrow = 3;
	}

	protected ITrapDefenseDevelopPreviewLevelInfo Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefenseDevelopPreviewLevelInfo data, bool isSelected, int gridIndex)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int id = data.Id;
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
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
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = buildingById.Value;
			string descDetail = value.DescDetail;
			value = buildingById.Value;
			instance2.SetLocalTextNew(text, descDetail, value.DescDetailArgs());
			flag = trapDefenseMachineIdInfo.Level == maxLevel;
			value2 = buildingTypeById.Value;
			num = value2.BranchCount;
		}
		else
		{
			Nullable auxiliaryById = TrapDefenseConfig.Instance.GetAuxiliaryById(Data.Id);
			TrapDefenseConfig instance3 = TrapDefenseConfig.Instance;
			TrapDefenseAuxiliary value3 = auxiliaryById.Value;
			Nullable auxiliaryTypeById = instance3.GetAuxiliaryTypeById(value3.AuxiliaryType);
			TrapDefenseAuxiliaryType value4 = auxiliaryTypeById.Value;
			int maxLevel2 = value4.MaxLevel;
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			value3 = auxiliaryById.Value;
			string descDetail2 = value3.DescDetail;
			value3 = auxiliaryById.Value;
			instance4.SetLocalTextNew(text2, descDetail2, value3.DescDetailArgs());
			flag = trapDefenseMachineIdInfo.Level == maxLevel2;
			value4 = auxiliaryTypeById.Value;
			num = value4.BranchCount;
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag && num > 1);
		}
		if (flag && num > 1)
		{
			string branchName = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetBranchName(trapDefenseMachineIdInfo.Branch);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), branchName);
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(data.IsCurLevel);
			}
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha((data.NeedAlpha == true) ? 0.5f : 1f);
		}
	}
}

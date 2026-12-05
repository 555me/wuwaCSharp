using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyGridItem : LoopScrollMediumItemGrid<AssemblyGridData>
{
	[StaticVariableRuleIgnore]
	private static GridRedDotInfo[] gridRedDotInfoList = new GridRedDotInfo[2]
	{
		new GridRedDotInfo
		{
			Id = ERouletteExploreId.声骸显像,
			CheckFunction = (AssemblyGridData data) => PhantomInteractModel.Instance.CheckAnyPhantomInteractUnlockRedDot()
		},
		new GridRedDotInfo
		{
			Id = ERouletteExploreId.摩托车声骸显像,
			CheckFunction = (AssemblyGridData data) => PhantomInteractModel.Instance.CheckAnyPhantomInteractUnlockRedDot()
		}
	};

	protected new AssemblyGridData? Data => base.Data as AssemblyGridData;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(AssemblyGridData data, bool isSelected, int gridIndex)
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			QualityType = (EQualityIconType)3,
			Data = data,
			IsOmitBottomText = false,
			IsNewOverRedDot = true
		};
		if (data.GridType == ERouletteGridType.EquipItem)
		{
			AssemblyEquipItemGridData assemblyEquipItemGridData = data as AssemblyEquipItemGridData;
			propMediumItemGrid.QualityId = assemblyEquipItemGridData.QualityId;
		}
		else
		{
			propMediumItemGrid.QualityId = 1;
		}
		if (data.RelativeIndex != 0)
		{
			propMediumItemGrid.SortIndex = data.RelativeIndex;
		}
		GridRedDotInfo gridRedDotInfo = null;
		GridRedDotInfo[] array = gridRedDotInfoList;
		foreach (GridRedDotInfo gridRedDotInfo2 in array)
		{
			if (gridRedDotInfo2.Id == (ERouletteExploreId)data.Id)
			{
				gridRedDotInfo = gridRedDotInfo2;
				break;
			}
		}
		if (gridRedDotInfo != null)
		{
			propMediumItemGrid.IsRedDotVisible = gridRedDotInfo.CheckFunction(data);
		}
		switch (data.GridType)
		{
		case ERouletteGridType.Explore:
		{
			AssemblyExploreGridData assemblyExploreGridData = data as AssemblyExploreGridData;
			propMediumItemGrid.SpriteIconPath = assemblyExploreGridData.IconPath;
			propMediumItemGrid.BottomTextId = assemblyExploreGridData.Name;
			propMediumItemGrid.IsNewVisible = assemblyExploreGridData.HasNew;
			break;
		}
		case ERouletteGridType.Function:
		{
			AssemblyFunctionGridData assemblyFunctionGridData = data as AssemblyFunctionGridData;
			if (assemblyFunctionGridData.IconPath.Contains("Atlas"))
			{
				propMediumItemGrid.SpriteIconPath = assemblyFunctionGridData.IconPath;
			}
			else
			{
				propMediumItemGrid.IconPath = assemblyFunctionGridData.IconPath;
			}
			propMediumItemGrid.BottomTextId = data.Name;
			break;
		}
		case ERouletteGridType.EquipItem:
		{
			AssemblyEquipItemGridData assemblyEquipItemGridData2 = data as AssemblyEquipItemGridData;
			propMediumItemGrid.ItemConfigId = assemblyEquipItemGridData2.Id;
			propMediumItemGrid.BottomText = assemblyEquipItemGridData2.ItemNum.ToString();
			CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(data.Id);
			if (commonItemData != null)
			{
				ItemInfo value = commonItemData.GetConfig().As<ItemInfo>().Value;
				propMediumItemGrid.BuffIconType = (EMediumItemGridBuffType)value.ItemBuffType;
			}
			break;
		}
		}
		Apply(propMediumItemGrid);
		Data.Index = gridIndex;
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetItemGridExtendToggle().SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetItemGridExtendToggle().SetToggleState((EToggleState)0, fireEvent, false, false);
	}
}

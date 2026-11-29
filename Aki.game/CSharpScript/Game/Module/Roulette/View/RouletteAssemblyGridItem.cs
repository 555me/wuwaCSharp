using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Roulette.View.Components;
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

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.RouletteRefreshNew, (Action)OnRefreshNew);
		EventSystem.Instance.Add(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.RouletteRefreshNew, (Action)OnRefreshNew);
		EventSystem.Instance.Remove(EEventName.OnRouletteVehicleIntegrationChanged, (Action)OnRouletteVehicleIntegrationChanged);
		base.OnRemoveEvents();
	}

	protected override void OnRefresh(AssemblyGridData data, bool isSelected, int gridIndex)
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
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
		bool flag = data.GridType == ERouletteGridType.Explore && data.Id == 7013;
		RefreshComponent(typeof(RouletteAssemblyVehicleIntegrationCircleComponent), flag, flag);
		RefreshComponentHierarchyIndex();
		Data.Index = gridIndex;
		SetSelected(isSelected);
	}

	private void OnRouletteVehicleIntegrationChanged()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (Data is AssemblyExploreGridData assemblyExploreGridData && Data.Id == 7013)
		{
			Nullable config = ConfigExploreToolsByPhantomSkillId.GetConfig(RouletteModel.Instance.GetCurrentAreaVehicleId(), true);
			if (config.HasValue)
			{
				ExploreTools value = config.Value;
				assemblyExploreGridData.IconPath = value.BackGround;
				SetIconSprite(assemblyExploreGridData.IconPath);
			}
		}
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

	private void OnRefreshNew()
	{
		if (Data is AssemblyExploreGridData { Id: 7013 } assemblyExploreGridData)
		{
			SetNewVisible(assemblyExploreGridData.HasNew);
			RefreshComponentVisible();
			RefreshComponentHierarchyIndex();
		}
	}
}

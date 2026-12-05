using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

internal class PhantomConfigRemoveItemGrid : LoopScrollMediumItemGrid<PhantomItemData>
{
	protected PhantomItemData? CurData;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().OnStateChange.Add((Action<EToggleState>)OnToggleClicked);
	}

	protected override void OnBeforeDestroy()
	{
		GetItemGridExtendToggle().OnStateChange.Remove((Action<EToggleState>)OnToggleClicked);
	}

	protected override void OnRefresh(PhantomItemData data, bool isSelected, int gridIndex)
	{
		CurData = data;
		RefreshPrivate(data);
	}

	private void RefreshPrivate(PhantomItemData data)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(data.GetUniqueId());
		if (phantomBattleData != null)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			propMediumItemGrid.Data = data;
			propMediumItemGrid.ItemConfigId = data.GetConfigId();
			propMediumItemGrid.IsLockVisible = data.GetIsLock();
			propMediumItemGrid.IsDeprecate = data.GetIsDeprecated();
			propMediumItemGrid.StarLevel = data.GetQuality();
			propMediumItemGrid.QualityId = phantomBattleData.GetQuality();
			propMediumItemGrid.Level = phantomBattleData.GetCost();
			propMediumItemGrid.IsLevelTextUseChangeColor = true;
			propMediumItemGrid.BottomTextId = "VisionLevel";
			propMediumItemGrid.BottomTextParameter = new object[1] { phantomBattleData.GetPhantomLevel() };
			propMediumItemGrid.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
			propMediumItemGrid.IsOmitBottomText = true;
			PropMediumItemGrid propMediumItemGrid2 = propMediumItemGrid;
			propMediumItemGrid2.StackDisplayInfo = new PhantomStackDisplay
			{
				StackCount = data.GetStackCount(),
				SelectedCount = 0,
				CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData)
			};
			SetSelected(bSelected: false);
			Apply(propMediumItemGrid2);
		}
	}

	private void OnToggleClicked(EToggleState state)
	{
		SetSelected(bSelected: false);
		if (CurData != null)
		{
			ItemController.Instance.OpenItemTipsByItemUid(CurData.GetUniqueId(), CurData.GetConfigId());
		}
	}
}

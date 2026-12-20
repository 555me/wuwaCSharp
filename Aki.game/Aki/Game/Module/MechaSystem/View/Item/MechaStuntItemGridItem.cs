using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaStuntItemGridItem : LoopScrollMediumItemGrid<MechaStuntItemGridData>
{
	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(MechaStuntItemGridData data, bool isSelected, int gridIndex)
	{
		(string, string) mechaStuntItemGridItemInfo = data.GetMechaStuntItemGridItemInfo();
		string item = mechaStuntItemGridItemInfo.Item1;
		string item2 = mechaStuntItemGridItemInfo.Item2;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			BottomTextId = item2,
			IsOmitBottomText = false,
			QualityId = 1,
			QualityType = (EQualityIconType)3,
			SpriteIconPath = item,
			IsNewOverRedDot = true,
			IsProhibitB = !data.IsUnlocked
		};
		if (data.EquippedSlotNumber != 0)
		{
			propMediumItemGrid.SortIndex = data.EquippedSlotNumber;
		}
		Apply(propMediumItemGrid);
		bool flag = data.StuntType switch
		{
			EMechaStuntType.FreeStunt => false, 
			EMechaStuntType.DynamicStunt => data.IsSelected, 
			_ => false, 
		};
		RefreshComponent(typeof(MediumItemGridMechaSkillSelectComponent), flag, flag);
		ERedDotName redDotName = ((data.StuntType == EMechaStuntType.FreeStunt) ? ERedDotName.MechaFreeStuntItem : ERedDotName.MechaDynamicStuntItem);
		RefreshComponent(typeof(MechaStuntItemGridRedDotComponent), data.CanShowRedDot, new MechaStuntItemGridRedDotData(redDotName, data.Id));
		RefreshComponentHierarchyIndex();
		data.GridIndex = gridIndex;
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
		if (Data is MechaStuntItemGridData { StuntType: EMechaStuntType.DynamicStunt } mechaStuntItemGridData)
		{
			mechaStuntItemGridData.IsSelected = true;
			RefreshComponent(typeof(MediumItemGridMechaSkillSelectComponent), true, true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
		if (Data is MechaStuntItemGridData { StuntType: EMechaStuntType.DynamicStunt } mechaStuntItemGridData)
		{
			mechaStuntItemGridData.IsSelected = false;
			RefreshComponent(typeof(MediumItemGridMechaSkillSelectComponent), false, false);
		}
	}
}

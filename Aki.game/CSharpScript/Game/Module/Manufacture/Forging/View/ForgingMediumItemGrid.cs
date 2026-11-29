using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class ForgingMediumItemGrid : LoopScrollMediumItemGrid<IWeaponForgingData>
{
	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnRefresh(IWeaponForgingData data, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int itemId = data.ItemId;
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(itemId).Value;
		int itemId2 = value.ItemId;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId2);
		if (itemConfigData != null)
		{
			int isUnlock = data.IsUnlock;
			bool flag = false;
			flag = ((isUnlock <= 0) ? ForgingController.Instance.CheckCanUnlock(itemId) : ForgingController.Instance.CheckCanForging(itemId));
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = itemId2,
				BottomTextId = itemConfigData.Name,
				IsProhibit = (isUnlock == 0),
				IsNewVisible = data.IsNew,
				IsDisable = (isUnlock > 0 && !flag),
				IsRedDotVisible = (flag && data.IsUnlock == 0),
				StarLevel = itemConfigData.QualityId,
				IsOmitBottomText = true,
				IsTimeFlagVisible = (data.ExistEndTime > 0.0)
			};
			Apply(parameters);
			SetSelected(isSelected);
		}
	}
}

using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class FurnitureHandBookItem : LoopScrollMediumItemGrid<IFurnitureHandBookItemData>
{
	private IFurnitureHandBookItemData? ItemData;

	protected override void OnRefresh(IFurnitureHandBookItemData data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
		Furniture furnitureConfig = data.FurnitureConfig;
		propMediumItemGrid.ItemConfigId = furnitureConfig.Id;
		propMediumItemGrid.IsLockVisible = data.IsLock;
		furnitureConfig = data.FurnitureConfig;
		propMediumItemGrid.BottomTextId = furnitureConfig.Name;
		propMediumItemGrid.Data = data;
		furnitureConfig = data.FurnitureConfig;
		propMediumItemGrid.QualityId = furnitureConfig.QualityId;
		propMediumItemGrid.IsRedDotVisible = data.RedDotVisible;
		propMediumItemGrid.IsDisable = data.IsLock;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SetSelected(bSelected: true);
		IFurnitureHandBookItemData? itemData = ItemData;
		if (itemData != null && itemData.RedDotVisible)
		{
			ItemData.RedDotVisible = false;
			FurnitureController instance = FurnitureController.Instance;
			IFurnitureHandBookItemData? itemData2 = ItemData;
			int furnitureHandBookItemRedDotAsRead;
			if (itemData2 == null)
			{
				furnitureHandBookItemRedDotAsRead = 0;
			}
			else
			{
				Furniture furnitureConfig = itemData2.FurnitureConfig;
				furnitureHandBookItemRedDotAsRead = furnitureConfig.Id;
			}
			instance.SetFurnitureHandBookItemRedDotAsRead(furnitureHandBookItemRedDotAsRead);
			SetRedDotVisible(false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	public object? GetKey()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IFurnitureHandBookItemData? itemData = ItemData;
		int? num;
		if (itemData == null)
		{
			num = null;
		}
		else
		{
			Furniture furnitureConfig = itemData.FurnitureConfig;
			num = furnitureConfig.Id;
		}
		return num;
	}
}

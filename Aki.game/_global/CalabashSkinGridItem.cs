using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public class CalabashSkinGridItem : LoopScrollSmallItemGrid<CalabashSkinData>
{
	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
		}
		CalabashSkinData calabashSkinData = Data as CalabashSkinData;
		if (calabashSkinData.IsNew)
		{
			CalabashSkinModel.Instance.RemoveCalabashSkinRedDot(calabashSkinData.SkinId);
			SetNewFlagVisible(false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(CalabashSkinData data, bool isSelected, int gridIndex)
	{
		Data = data;
		PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
		{
			Data = data,
			IconPath = (data.IsEmptyData ? SkinConfig.Instance.GetDefaultCalabashSkinIconPath() : null),
			ItemConfigId = (data.IsEmptyData ? ((int?)null) : new int?(data.SkinId)),
			IsNewVisible = data.IsNew,
			QualityId = (data.IsEmptyData ? new int?(5) : ((int?)null))
		};
		Apply(propSmallItemGrid);
		SetSelected(isSelected);
		SetLockBlackVisible(data.GetIsLock());
		RefreshVisible();
		if (data.IsEmptyData)
		{
			SetSkinQualityByParameters(propSmallItemGrid);
			RefreshSkinByDefault(propSmallItemGrid.QualityId.Value, InventoryDefine.EItemDataType.CalabashSkinItem);
		}
	}

	public void RefreshVisible()
	{
		CalabashSkinData calabashSkinData = Data as CalabashSkinData;
		SetSelectVisible(calabashSkinData.IsCurrentEquipSkinId());
	}
}

using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;

public class FlySkinGridItem : LoopScrollSmallItemGrid<FlySkinGridData>
{
	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		FlySkinGridData flySkinGridData = Data as FlySkinGridData;
		if (flySkinGridData.GetIsNew())
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.FlySkinRedDot, flySkinGridData.SkinId);
			SetNewFlagVisible(false);
			EventSystem.Instance.Emit(EEventName.RefreshFlySkinChildTabRed, flySkinGridData.SkinType);
			FlySkinController.Instance.UpdateAllRoleSkinRedDot();
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(FlySkinGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IconPath = (data.IsEmptyData ? SkinConfig.Instance.GetDefaultFlySkinIconPath(data.SkinType) : null),
			ItemConfigId = (data.IsEmptyData ? ((int?)null) : new int?(data.SkinId)),
			IsNewVisible = data.GetIsNew(),
			IsLockVisibleBlack = data.GetIsLock()
		};
		Apply(parameters);
		SetSelected(isSelected);
		RefreshEquipState();
		SetRoleHead(null);
	}

	public void RefreshEquipState()
	{
		FlySkinGridData flySkinGridData = Data as FlySkinGridData;
		SetSelectVisible(flySkinGridData.IsCurrentEquipSkinId());
	}
}

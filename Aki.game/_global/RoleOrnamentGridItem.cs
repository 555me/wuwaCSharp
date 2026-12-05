public class RoleOrnamentGridItem : LoopScrollSmallItemGrid<IRoleOrnamentGridData>
{
	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
		}
		if (Data != null)
		{
			int ornamentId = ((IRoleOrnamentGridData)Data).OrnamentId;
			RoleOrnamentModel instance = RoleOrnamentModel.Instance;
			if (instance.IsOrnamentNewlyAcquired(ornamentId))
			{
				instance.SetOrnamentNewlyAcquired(ornamentId, value: false);
			}
			if (instance.IsOrnamentNewlyAdded(ornamentId))
			{
				instance.SetOrnamentNewlyViewed(ornamentId);
			}
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(IRoleOrnamentGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		int ornamentId = data.OrnamentId;
		int skinId = data.SkinId;
		CharacterOrnamentSmallItemGrid parameters = new CharacterOrnamentSmallItemGrid
		{
			Data = data,
			ItemConfigId = ornamentId,
			IsLockVisibleBlack = !RoleOrnamentModel.Instance.IsOwnOrnament(ornamentId),
			IsOrnamentConflictVisible = (skinId != 0 && RoleOrnamentModel.Instance.IsOrnamentConflictOnSkin(ornamentId, skinId, includeDefault: false))
		};
		Apply(parameters);
		SetSelectVisible(RoleOrnamentModel.Instance.IsSkinWearingOrnament(ornamentId, skinId));
		SetSelected(isSelected);
		RefreshRedDotVisible();
	}

	public void RefreshRedDotVisible()
	{
		if (Data is IRoleOrnamentGridData { OrnamentId: var ornamentId })
		{
			RoleOrnamentModel instance = RoleOrnamentModel.Instance;
			bool value = instance.IsOrnamentNewlyAdded(ornamentId) || instance.IsOrnamentNewlyAcquired(ornamentId);
			SetRedDotVisible(value);
		}
	}

	public override object? GetKey(IRoleOrnamentGridData data, int gridIndex)
	{
		return data.OrnamentId;
	}
}

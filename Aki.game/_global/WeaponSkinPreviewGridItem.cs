using CSharpScript.Game.Module.Skin;

public class WeaponSkinPreviewGridItem : LoopScrollSmallItemGrid<WeaponSkinData>
{
	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(WeaponSkinData data, bool isSelected, int gridIndex)
	{
		Data = data;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IconPath = (data.IsEmptyData ? SkinConfig.Instance.GetDefaultWeaponSkinIconPath() : null),
			ItemConfigId = (data.IsEmptyData ? ((int?)null) : new int?(data.SkinId)),
			IsNewVisible = false
		};
		Apply(parameters);
		SetSelected(isSelected);
	}
}

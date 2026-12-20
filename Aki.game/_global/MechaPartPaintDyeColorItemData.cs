public class MechaPartPaintDyeColorItemData
{
	public const int DefaultDyeColorId = 0;

	public const string DefaultDyeColorValue = "585858";

	public int ZoneId;

	public int DyeColorId;

	public string ColorValue = string.Empty;

	public bool IsSelected;

	public bool IsDefault;

	public bool IsOwned;

	public bool IsBanned;

	public bool IsNewUnlock;

	public bool IsSameItem(MechaPartPaintDyeColorItemData other)
	{
		if (ZoneId == other.ZoneId && DyeColorId == other.DyeColorId && IsDefault == other.IsDefault)
		{
			return ColorValue == other.ColorValue;
		}
		return false;
	}

	public void CopyFrom(MechaPartPaintDyeColorItemData other)
	{
		ZoneId = other.ZoneId;
		DyeColorId = other.DyeColorId;
		ColorValue = other.ColorValue;
		IsSelected = other.IsSelected;
		IsDefault = other.IsDefault;
		IsOwned = other.IsOwned;
		IsBanned = other.IsBanned;
		IsNewUnlock = other.IsNewUnlock;
	}
}

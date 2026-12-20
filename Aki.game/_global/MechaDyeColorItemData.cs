public class MechaDyeColorItemData
{
	public int ZoneId;

	public int DyeColorId;

	public bool IsDefault;

	public bool IsSameItem(MechaDyeColorItemData other)
	{
		return ZoneId == other.ZoneId;
	}

	public void CopyFrom(MechaDyeColorItemData other)
	{
		ZoneId = other.ZoneId;
		DyeColorId = other.DyeColorId;
		IsDefault = other.IsDefault;
	}
}

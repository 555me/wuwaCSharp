using System.Collections.Generic;

public class MechaPartPaintDyeZoneItemData
{
	public int ZoneId;

	public bool SupportDye;

	public List<MechaPartPaintDyeColorItemData> Colors = new List<MechaPartPaintDyeColorItemData>();

	public bool IsSameItem(MechaPartPaintDyeZoneItemData other)
	{
		if (ZoneId != other.ZoneId || Colors.Count != other.Colors.Count)
		{
			return false;
		}
		for (int i = 0; i < Colors.Count; i++)
		{
			if (!Colors[i].IsSameItem(other.Colors[i]))
			{
				return false;
			}
		}
		return true;
	}

	public void CopyFrom(MechaPartPaintDyeZoneItemData other)
	{
		SupportDye = other.SupportDye;
		for (int i = 0; i < Colors.Count; i++)
		{
			Colors[i].CopyFrom(other.Colors[i]);
		}
	}
}

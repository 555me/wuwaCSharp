public class MechaPartTypeItemData
{
	public EMechaPartType PartType;

	public int EquippedPartId;

	public bool IsSelected;

	public EMechaEditTagState EditTagState;

	public bool HasRedDot;

	public bool IsLast;

	public bool IsSameItem(MechaPartTypeItemData other)
	{
		return PartType == other.PartType;
	}

	public void CopyFrom(MechaPartTypeItemData other)
	{
		PartType = other.PartType;
		EquippedPartId = other.EquippedPartId;
		IsSelected = other.IsSelected;
		EditTagState = other.EditTagState;
		HasRedDot = other.HasRedDot;
		IsLast = other.IsLast;
	}
}

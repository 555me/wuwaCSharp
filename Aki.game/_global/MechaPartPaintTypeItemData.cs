public class MechaPartPaintTypeItemData
{
	public EMechaPartType PartType;

	public bool SupportPaint;

	public bool IsSelected;

	public bool IsLast;

	public bool IsInteractive;

	public EMechaEditTagState EditTagState;

	public bool HasRedDot;

	public bool IsSameItem(MechaPartPaintTypeItemData other)
	{
		return PartType == other.PartType;
	}

	public void CopyFrom(MechaPartPaintTypeItemData other)
	{
		PartType = other.PartType;
		SupportPaint = other.SupportPaint;
		IsSelected = other.IsSelected;
		IsLast = other.IsLast;
		IsInteractive = other.IsInteractive;
		EditTagState = other.EditTagState;
		HasRedDot = other.HasRedDot;
	}
}

public class MechaPartPaintChromaItemData
{
	public const int ResetChromaId = 0;

	public int ChromaId;

	public bool IsReset;

	public bool IsSelected;

	public bool IsOwned;

	public bool IsBanned;

	public bool IsNewUnlock;

	public bool IsSameItem(MechaPartPaintChromaItemData other)
	{
		if (ChromaId == other.ChromaId)
		{
			return IsReset == other.IsReset;
		}
		return false;
	}

	public void CopyFrom(MechaPartPaintChromaItemData other)
	{
		ChromaId = other.ChromaId;
		IsReset = other.IsReset;
		IsSelected = other.IsSelected;
		IsOwned = other.IsOwned;
		IsBanned = other.IsBanned;
		IsNewUnlock = other.IsNewUnlock;
	}
}

public class MechaPartSelectItemData
{
	public int PartId;

	public bool IsEquipped;

	public bool IsOwned;

	public bool IsConflict;

	public int ConflictPartId;

	public bool IsNew;

	public bool IsNewUnlock;

	public bool IsDefault;

	public bool HasAppliedPaint;

	public bool HasAppliedChroma;

	public bool HasAppliedDye;

	public int QualityId;

	public void CopyFrom(MechaPartSelectItemData other)
	{
		PartId = other.PartId;
		IsEquipped = other.IsEquipped;
		IsOwned = other.IsOwned;
		IsConflict = other.IsConflict;
		ConflictPartId = other.ConflictPartId;
		IsNew = other.IsNew;
		IsNewUnlock = other.IsNewUnlock;
		IsDefault = other.IsDefault;
		HasAppliedPaint = other.HasAppliedPaint;
		HasAppliedChroma = other.HasAppliedChroma;
		HasAppliedDye = other.HasAppliedDye;
		QualityId = other.QualityId;
	}
}

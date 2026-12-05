namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideTargetRangeT
{
	public int RangeEntity { get; set; }

	public THideRangeConfigUnion HideConfig { get; set; }

	public bool IsHideSimpleNpc { get; set; }

	public bool IsHidePasserByNpc { get; set; }

	public byte NullMask { get; set; }

	public IHideTargetRangeT()
	{
		RangeEntity = 0;
		HideConfig = null;
		IsHideSimpleNpc = false;
		IsHidePasserByNpc = false;
		NullMask = 0;
	}
}

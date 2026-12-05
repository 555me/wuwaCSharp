namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableTemporaryTeleportT
{
	public bool Enable { get; set; }

	public int RangeEntity { get; set; }

	public IEnableTemporaryTeleportT()
	{
		Enable = false;
		RangeEntity = 0;
	}
}

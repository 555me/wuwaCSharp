namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPosRollbackConfigT
{
	public int RangeEntityId { get; set; }

	public int PositionEntityId { get; set; }

	public bool GravityFlip { get; set; }

	public byte NullMask { get; set; }

	public IPosRollbackConfigT()
	{
		RangeEntityId = 0;
		PositionEntityId = 0;
		GravityFlip = false;
		NullMask = 0;
	}
}

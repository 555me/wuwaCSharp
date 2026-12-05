namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFixedPosT
{
	public ETeleportType Type { get; set; }

	public IPosAT TargetPos { get; set; }

	public IFixedPosT()
	{
		Type = ETeleportType.FixedPos;
		TargetPos = null;
	}
}

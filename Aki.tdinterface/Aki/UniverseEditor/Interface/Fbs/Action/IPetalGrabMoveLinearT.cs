namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPetalGrabMoveLinearT
{
	public EPetalGrabMoveType Type { get; set; }

	public int StartHalfWidth { get; set; }

	public int EndHalfWidth { get; set; }

	public IPetalGrabMoveLinearT()
	{
		Type = EPetalGrabMoveType.Linear;
		StartHalfWidth = 0;
		EndHalfWidth = 0;
	}
}

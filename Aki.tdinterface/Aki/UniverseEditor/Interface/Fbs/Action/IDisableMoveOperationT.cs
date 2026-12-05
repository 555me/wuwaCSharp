namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableMoveOperationT
{
	public EMoveOperationType Type { get; set; }

	public bool Forward { get; set; }

	public bool Back { get; set; }

	public bool Left { get; set; }

	public bool Right { get; set; }

	public bool ForceWalk { get; set; }

	public bool ForceJog { get; set; }

	public bool ForbidSprint { get; set; }

	public bool ForbidAndDisableSprint { get; set; }

	public bool ForbidAndDisableMotorcycleSprint { get; set; }

	public bool DisableClimbAndStep { get; set; }

	public byte NullMask { get; set; }

	public IDisableMoveOperationT()
	{
		Type = EMoveOperationType.Enable;
		Forward = false;
		Back = false;
		Left = false;
		Right = false;
		ForceWalk = false;
		ForceJog = false;
		ForbidSprint = false;
		ForbidAndDisableSprint = false;
		ForbidAndDisableMotorcycleSprint = false;
		DisableClimbAndStep = false;
		NullMask = 0;
	}
}

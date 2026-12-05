namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPositionDrivenMoveDriveModeT
{
	public ESplineMoveDriveMode Type { get; set; }

	public bool IsFixedPitch { get; set; }

	public byte NullMask { get; set; }

	public IPositionDrivenMoveDriveModeT()
	{
		Type = ESplineMoveDriveMode.InputDriven;
		IsFixedPitch = false;
		NullMask = 0;
	}
}

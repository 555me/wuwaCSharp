namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInputDrivenMoveDriveModeT
{
	public ESplineMoveDriveMode Type { get; set; }

	public IInputDrivenMoveDriveModeT()
	{
		Type = ESplineMoveDriveMode.InputDriven;
	}
}

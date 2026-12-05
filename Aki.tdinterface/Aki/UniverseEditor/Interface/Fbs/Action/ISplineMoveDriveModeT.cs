namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveDriveModeT
{
	public ESplineMoveDriveMode Type { get; set; }

	public ISplineMoveDriveModeT()
	{
		Type = ESplineMoveDriveMode.InputDriven;
	}
}

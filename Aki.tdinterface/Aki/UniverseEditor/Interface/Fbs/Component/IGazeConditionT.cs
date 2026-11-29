using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGazeConditionT
{
	public int GazeInDistance { get; set; }

	public IConeTriggerShapeT ScanRange { get; set; }

	public byte NullMask { get; set; }

	public IGazeConditionT()
	{
		GazeInDistance = 0;
		ScanRange = null;
		NullMask = 0;
	}
}

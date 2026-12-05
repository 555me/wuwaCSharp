namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGazeNextPointAfterInteractT
{
	public IGazeConditionT GazeCondition { get; set; }

	public IGazePerformanceT GazePerformance { get; set; }

	public IGazeNextPointAfterInteractT()
	{
		GazeCondition = null;
		GazePerformance = null;
	}
}

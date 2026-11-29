using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IObstacleDetectionConfigT
{
	public ITrafficMatchTargetT ObstacleDetectionType { get; set; }

	public TTriggerShapeUnion ExtraObstacleDetectionRange { get; set; }

	public IObstacleDetectionConfigT()
	{
		ObstacleDetectionType = null;
		ExtraObstacleDetectionRange = null;
	}
}

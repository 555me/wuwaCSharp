using Aki.Config;

namespace CSharpScript.Game.Module.AdventureGuide;

public class DungeonDetectionRecord : DetectionRecord<DungeonDetection>
{
	public DungeonDetectionRecord(DungeonDetection conf, bool isLock, long? refreshTime)
		: base(in conf, isLock, refreshTime)
	{
	}
}

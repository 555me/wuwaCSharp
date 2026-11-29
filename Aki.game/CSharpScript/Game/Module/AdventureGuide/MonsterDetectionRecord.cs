using Aki.Config;

namespace CSharpScript.Game.Module.AdventureGuide;

public class MonsterDetectionRecord : DetectionRecord<MonsterDetection>
{
	public MonsterDetectionRecord(MonsterDetection conf, bool isLock, long? refreshTime)
		: base(in conf, isLock, refreshTime)
	{
	}
}

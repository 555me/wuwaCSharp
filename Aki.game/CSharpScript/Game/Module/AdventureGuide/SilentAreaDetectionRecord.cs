using Aki.Config;

namespace CSharpScript.Game.Module.AdventureGuide;

public class SilentAreaDetectionRecord : DetectionRecord<SilentAreaDetection>
{
	public SilentAreaDetectionRecord(SilentAreaDetection conf, bool isLock, long? refreshTime)
		: base(in conf, isLock, refreshTime)
	{
	}
}

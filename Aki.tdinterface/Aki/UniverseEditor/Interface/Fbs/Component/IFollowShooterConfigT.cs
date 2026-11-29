using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterConfigT
{
	public EFollowShooterType Type { get; set; }

	public IFollowShooterConfigT()
	{
		Type = EFollowShooterType.JellyFish;
	}
}

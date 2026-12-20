using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

public class FollowShooterProcessorFactory
{
	public static FollowShooterProcessorBase CreateProcessor(IFollowShooterConfig? config)
	{
		if (config is IFollowShooterJellyFishConfig)
		{
			return new JellyfishFollowShooterProcessor(config);
		}
		return new NormalFollowShooterProcessor(config);
	}
}

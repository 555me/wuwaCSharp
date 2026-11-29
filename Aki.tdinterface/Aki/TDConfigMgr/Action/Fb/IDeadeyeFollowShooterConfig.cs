using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeadeyeFollowShooterConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeFollowShooterConfig Instance;

	public virtual string DeadeyeShooterDa => Instance.DeadeyeShooterDa;

	public static IDeadeyeFollowShooterConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeFollowShooterConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeadeyeFollowShooterConfig
		{
			Instance = instance.Value
		};
	}
}

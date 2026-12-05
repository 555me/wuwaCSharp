using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFollowShooterResetToPlayer : IFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterResetToPlayer Instance;

	public override EFollowShooterLeisureInteractType Type => (EFollowShooterLeisureInteractType)Instance.Type;

	public static IFollowShooterResetToPlayer Create(Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterResetToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterResetToPlayer
		{
			Instance = instance.Value
		};
	}
}

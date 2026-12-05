using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientFollowShooterResetToPlayer : IClientFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterResetToPlayer Instance;

	public override EClientFollowShooterLeisureInteractType Type => (EClientFollowShooterLeisureInteractType)Instance.Type;

	public static IClientFollowShooterResetToPlayer Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterResetToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientFollowShooterResetToPlayer
		{
			Instance = instance.Value
		};
	}
}

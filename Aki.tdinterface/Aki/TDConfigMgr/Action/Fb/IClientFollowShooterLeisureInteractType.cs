using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterLeisureInteractType Instance;

	public virtual EClientFollowShooterLeisureInteractType Type => (EClientFollowShooterLeisureInteractType)Instance.Type;

	public static IClientFollowShooterLeisureInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterLeisureInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientFollowShooterLeisureInteractType
		{
			Instance = instance.Value
		};
	}
}

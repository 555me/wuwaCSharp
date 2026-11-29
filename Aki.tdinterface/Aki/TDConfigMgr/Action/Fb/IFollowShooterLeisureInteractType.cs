using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterLeisureInteractType Instance;

	public virtual EFollowShooterLeisureInteractType Type => (EFollowShooterLeisureInteractType)Instance.Type;

	public static IFollowShooterLeisureInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterLeisureInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterLeisureInteractType
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientFollowShooterPlayAnimation : IClientFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterPlayAnimation Instance;

	public override EClientFollowShooterLeisureInteractType Type => (EClientFollowShooterLeisureInteractType)Instance.Type;

	public virtual string Montage => Instance.Montage;

	public static IClientFollowShooterPlayAnimation Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterPlayAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientFollowShooterPlayAnimation
		{
			Instance = instance.Value
		};
	}
}

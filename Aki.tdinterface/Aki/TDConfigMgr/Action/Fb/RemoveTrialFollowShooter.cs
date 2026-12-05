using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveTrialFollowShooter : ActionParams
{
	private IRemoveTrialFollowShooter Instance;

	public virtual int Id => Instance.Id;

	public static RemoveTrialFollowShooter Create(IRemoveTrialFollowShooter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveTrialFollowShooter
		{
			Instance = instance.Value
		};
	}
}

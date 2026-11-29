using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientUnlockAchievementSystemItem : ActionParams
{
	private IClientUnlockAchievementSystemItem Instance;

	public virtual int Id => Instance.Id;

	public static ClientUnlockAchievementSystemItem Create(IClientUnlockAchievementSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientUnlockAchievementSystemItem
		{
			Instance = instance.Value
		};
	}
}

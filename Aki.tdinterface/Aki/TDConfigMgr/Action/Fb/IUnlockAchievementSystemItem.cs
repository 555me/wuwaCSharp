using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnlockAchievementSystemItem : IUnlockSystemItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnlockAchievementSystemItem Instance;

	public override EUnlockSystemItemType Type => (EUnlockSystemItemType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IUnlockAchievementSystemItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnlockAchievementSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnlockAchievementSystemItem
		{
			Instance = instance.Value
		};
	}
}

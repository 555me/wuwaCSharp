using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestUnlockDelayTime
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestUnlockDelayTime Instance;

	public virtual int Day => Instance.Day;

	public virtual int Hour => Instance.Hour;

	public virtual int Minute => Instance.Minute;

	public static IQuestUnlockDelayTime Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestUnlockDelayTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestUnlockDelayTime
		{
			Instance = instance.Value
		};
	}
}

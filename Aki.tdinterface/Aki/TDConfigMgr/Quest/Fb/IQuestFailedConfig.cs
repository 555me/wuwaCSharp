using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestFailedConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConfig Instance;

	public virtual EOnlineParticipateRule? OnlineParticipateRule
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EOnlineParticipateRule)Instance.OnlineParticipateRule;
		}
	}

	public static IQuestFailedConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestFailedConfig
		{
			Instance = instance.Value
		};
	}
}

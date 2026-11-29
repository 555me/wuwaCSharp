using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IChildQuestConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IChildQuestConfig Instance;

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

	public static IChildQuestConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IChildQuestConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChildQuestConfig
		{
			Instance = instance.Value
		};
	}
}

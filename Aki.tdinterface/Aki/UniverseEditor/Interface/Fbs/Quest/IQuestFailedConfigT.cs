using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConfigT
{
	public EOnlineParticipateRule OnlineParticipateRule { get; set; }

	public byte NullMask { get; set; }

	public IQuestFailedConfigT()
	{
		OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer;
		NullMask = 0;
	}
}

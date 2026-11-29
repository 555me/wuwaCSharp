using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IChildQuestConfigT
{
	public EOnlineParticipateRule OnlineParticipateRule { get; set; }

	public byte NullMask { get; set; }

	public IChildQuestConfigT()
	{
		OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer;
		NullMask = 0;
	}
}

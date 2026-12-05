namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionFunctionalConfigItemT
{
	public EOnlineParticipateRule OnlineParticipateRule { get; set; }

	public bool IsDetectScreenOccupation { get; set; }

	public bool IsWithResultOnly { get; set; }

	public bool IsOperatePlayer { get; set; }

	public byte NullMask { get; set; }

	public IActionFunctionalConfigItemT()
	{
		OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer;
		IsDetectScreenOccupation = false;
		IsWithResultOnly = false;
		IsOperatePlayer = false;
		NullMask = 0;
	}
}

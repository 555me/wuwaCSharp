namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionConfigItemT
{
	public EOnlineParticipateRule OnlineParticipateRule { get; set; }

	public bool IsDetectScreenOccupation { get; set; }

	public bool IsWithResultOnly { get; set; }

	public bool IsOperatePlayer { get; set; }

	public string CnName { get; set; }

	public byte NullMask { get; set; }

	public IActionConfigItemT()
	{
		OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer;
		IsDetectScreenOccupation = false;
		IsWithResultOnly = false;
		IsOperatePlayer = false;
		CnName = null;
		NullMask = 0;
	}
}

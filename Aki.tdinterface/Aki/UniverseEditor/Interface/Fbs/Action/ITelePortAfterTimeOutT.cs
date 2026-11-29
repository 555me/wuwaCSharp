namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITelePortAfterTimeOutT
{
	public ETeammateTeleportType Type { get; set; }

	public int TimeOut { get; set; }

	public ITelePortAfterTimeOutT()
	{
		Type = ETeammateTeleportType.TelePortAfterTimeOut;
		TimeOut = 0;
	}
}

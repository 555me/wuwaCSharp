namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeammateTeleportConfigT
{
	public ETeammateTeleportType Type { get; set; }

	public ITeammateTeleportConfigT()
	{
		Type = ETeammateTeleportType.TelePortAfterTimeOut;
	}
}

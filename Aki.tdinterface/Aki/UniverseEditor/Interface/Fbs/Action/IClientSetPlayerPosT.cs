namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetPlayerPosT
{
	public TClientTeleportConfigUnion TelePortConfig { get; set; }

	public IClientSetPlayerPosT()
	{
		TelePortConfig = null;
	}
}

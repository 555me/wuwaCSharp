namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IConnectionGroupT
{
	public int EditorPort { get; set; }

	public int GameClientGmPort { get; set; }

	public IConnectionIpEndPointT P4Proxy { get; set; }

	public IGameServerConnectionConfigT GameServerConfig { get; set; }

	public IConnectionGroupT()
	{
		EditorPort = 0;
		GameClientGmPort = 0;
		P4Proxy = null;
		GameServerConfig = null;
	}
}

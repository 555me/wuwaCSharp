public class LoginMapConfig
{
	public int MapId;

	public string MapName = string.Empty;

	public LoginMapConfig(int mapId, string mapName)
	{
		MapId = mapId;
		MapName = mapName;
	}
}

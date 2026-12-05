public class ServerData
{
	public ServerConfig Config = new ServerConfig();

	public ServerData(ServerConfig config = null)
	{
		if (config != null)
		{
			Config = config;
		}
	}

	public ServerData SetIp(string ip)
	{
		Config.Ip = ip;
		return this;
	}
}

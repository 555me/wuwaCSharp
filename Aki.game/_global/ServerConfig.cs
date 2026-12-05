public class ServerConfig
{
	public string Ip = string.Empty;

	public string Port = string.Empty;

	public string Name = string.Empty;

	public int Order;

	public ServerConfig(string ip = "", string port = "", string name = "", int order = 0)
	{
		Ip = ip;
		Port = port;
		Name = name;
		Order = order;
	}
}

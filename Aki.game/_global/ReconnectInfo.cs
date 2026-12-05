public class ReconnectInfo
{
	public string Token = string.Empty;

	public string Host = string.Empty;

	public int Port;

	public ReconnectInfo(string token, string host, int port)
	{
		Token = token;
		Host = host;
		Port = port;
	}
}

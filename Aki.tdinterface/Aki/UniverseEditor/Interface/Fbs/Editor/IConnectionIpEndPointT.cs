namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IConnectionIpEndPointT
{
	public string Address { get; set; }

	public int Port { get; set; }

	public IConnectionIpEndPointT()
	{
		Address = null;
		Port = 0;
	}
}

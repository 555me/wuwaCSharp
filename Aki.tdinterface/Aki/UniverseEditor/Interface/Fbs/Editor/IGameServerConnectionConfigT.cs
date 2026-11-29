namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IGameServerConnectionConfigT
{
	public string LocalGameServerNode { get; set; }

	public int LocalGameServerApiPort { get; set; }

	public int LocalGameServerLoginPort { get; set; }

	public byte NullMask { get; set; }

	public IGameServerConnectionConfigT()
	{
		LocalGameServerNode = null;
		LocalGameServerApiPort = 0;
		LocalGameServerLoginPort = 0;
		NullMask = 0;
	}
}

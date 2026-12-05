namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public class ISyncBlockT
{
	public string Path { get; set; }

	public string Data { get; set; }

	public ISyncBlockT()
	{
		Path = null;
		Data = null;
	}
}

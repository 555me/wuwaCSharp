namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public class IPlaceholderT
{
	public TPlaceholderType Type { get; set; }

	public string Name { get; set; }

	public int NodeId { get; set; }

	public int Segment { get; set; }

	public string Data { get; set; }

	public string Path { get; set; }

	public IPlaceholderT()
	{
		Type = TPlaceholderType.BuffIdList;
		Name = null;
		NodeId = 0;
		Segment = 0;
		Data = null;
		Path = null;
	}
}

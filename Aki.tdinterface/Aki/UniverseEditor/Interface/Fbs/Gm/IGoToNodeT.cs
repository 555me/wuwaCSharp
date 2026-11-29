namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGoToNodeT
{
	public EGmCommand Type { get; set; }

	public EGoToNodeTreeType TreeType { get; set; }

	public int TreeId { get; set; }

	public int NodeId { get; set; }

	public IGoToNodeT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		TreeType = EGoToNodeTreeType.None;
		TreeId = 0;
		NodeId = 0;
	}
}

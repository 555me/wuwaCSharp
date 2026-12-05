namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSystemBoardWithReturnT
{
	public TOpenSystemBoardWithReturnUnion SystemType { get; set; }

	public IOpenSystemBoardWithReturnT()
	{
		SystemType = null;
	}
}

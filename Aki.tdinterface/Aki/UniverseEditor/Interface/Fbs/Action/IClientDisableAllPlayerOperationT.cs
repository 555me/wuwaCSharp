namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientDisableAllPlayerOperationT
{
	public EPlayerOperationType Type { get; set; }

	public EDisplayModeInPlayerOp DisplayMode { get; set; }

	public byte NullMask { get; set; }

	public IClientDisableAllPlayerOperationT()
	{
		Type = EPlayerOperationType.EnableAll;
		DisplayMode = EDisplayModeInPlayerOp.ShowUi;
		NullMask = 0;
	}
}

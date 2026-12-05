namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAllPlayerOperationT
{
	public EPlayerOperationType Type { get; set; }

	public EDisplayModeInPlayerOp DisplayMode { get; set; }

	public bool IsUiFadeEffect { get; set; }

	public byte NullMask { get; set; }

	public IDisableAllPlayerOperationT()
	{
		Type = EPlayerOperationType.EnableAll;
		DisplayMode = EDisplayModeInPlayerOp.ShowUi;
		IsUiFadeEffect = false;
		NullMask = 0;
	}
}

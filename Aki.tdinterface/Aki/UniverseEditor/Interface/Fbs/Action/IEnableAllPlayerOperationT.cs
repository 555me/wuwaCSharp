namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAllPlayerOperationT
{
	public EPlayerOperationType Type { get; set; }

	public bool IsUiFadeEffect { get; set; }

	public byte NullMask { get; set; }

	public IEnableAllPlayerOperationT()
	{
		Type = EPlayerOperationType.EnableAll;
		IsUiFadeEffect = false;
		NullMask = 0;
	}
}

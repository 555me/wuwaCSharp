namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEnableAllPlayerOperationT
{
	public EPlayerOperationType Type { get; set; }

	public IClientEnableAllPlayerOperationT()
	{
		Type = EPlayerOperationType.EnableAll;
	}
}

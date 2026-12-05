namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiOperationTypeT
{
	public EUiOperationType Type { get; set; }

	public IUiOperationTypeT()
	{
		Type = EUiOperationType.Enable;
	}
}

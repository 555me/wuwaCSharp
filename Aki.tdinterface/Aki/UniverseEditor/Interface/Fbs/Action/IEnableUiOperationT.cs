namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableUiOperationT
{
	public EUiOperationType Type { get; set; }

	public IEnableUiOperationT()
	{
		Type = EUiOperationType.Enable;
	}
}

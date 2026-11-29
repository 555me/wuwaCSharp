namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableUiOperationT
{
	public EUiOperationType Type { get; set; }

	public IDisableUiOperationT()
	{
		Type = EUiOperationType.Enable;
	}
}

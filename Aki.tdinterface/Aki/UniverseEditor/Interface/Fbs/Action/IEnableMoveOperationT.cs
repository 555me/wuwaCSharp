namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableMoveOperationT
{
	public EMoveOperationType Type { get; set; }

	public IEnableMoveOperationT()
	{
		Type = EMoveOperationType.Enable;
	}
}

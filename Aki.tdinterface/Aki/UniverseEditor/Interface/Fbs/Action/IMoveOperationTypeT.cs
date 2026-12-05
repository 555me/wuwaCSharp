namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveOperationTypeT
{
	public EMoveOperationType Type { get; set; }

	public IMoveOperationTypeT()
	{
		Type = EMoveOperationType.Enable;
	}
}

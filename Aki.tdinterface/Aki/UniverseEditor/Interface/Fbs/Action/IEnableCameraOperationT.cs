namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableCameraOperationT
{
	public ECameraOperationType Type { get; set; }

	public IEnableCameraOperationT()
	{
		Type = ECameraOperationType.Enable;
	}
}

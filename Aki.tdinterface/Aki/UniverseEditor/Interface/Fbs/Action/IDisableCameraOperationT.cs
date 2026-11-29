namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableCameraOperationT
{
	public ECameraOperationType Type { get; set; }

	public IDisableCameraOperationT()
	{
		Type = ECameraOperationType.Enable;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraOperationTypeT
{
	public ECameraOperationType Type { get; set; }

	public ICameraOperationTypeT()
	{
		Type = ECameraOperationType.Enable;
	}
}

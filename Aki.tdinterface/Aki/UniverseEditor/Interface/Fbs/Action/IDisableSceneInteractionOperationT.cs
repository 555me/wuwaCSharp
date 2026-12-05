namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableSceneInteractionOperationT
{
	public ESceneInteractionOperationType Type { get; set; }

	public IDisableSceneInteractionOperationT()
	{
		Type = ESceneInteractionOperationType.Enable;
	}
}

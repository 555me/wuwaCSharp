namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSceneInteractionOperationT
{
	public ESceneInteractionOperationType Type { get; set; }

	public IEnableSceneInteractionOperationT()
	{
		Type = ESceneInteractionOperationType.Enable;
	}
}

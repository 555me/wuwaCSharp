namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneInteractionOperationTypeT
{
	public ESceneInteractionOperationType Type { get; set; }

	public ISceneInteractionOperationTypeT()
	{
		Type = ESceneInteractionOperationType.Enable;
	}
}

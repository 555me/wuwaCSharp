namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleOperationBaseT
{
	public ESceneUiSubtitleOperationType Type { get; set; }

	public ISceneUiSubtitleOperationBaseT()
	{
		Type = ESceneUiSubtitleOperationType.Spawn;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveSceneUiSubtitleT
{
	public ESceneUiSubtitleOperationType Type { get; set; }

	public string Mark { get; set; }

	public IRemoveSceneUiSubtitleT()
	{
		Type = ESceneUiSubtitleOperationType.Spawn;
		Mark = null;
	}
}

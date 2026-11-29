namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifySceneUiSubtitleT
{
	public TSceneUiSubtitleOperationUnion Config { get; set; }

	public IModifySceneUiSubtitleT()
	{
		Config = null;
	}
}

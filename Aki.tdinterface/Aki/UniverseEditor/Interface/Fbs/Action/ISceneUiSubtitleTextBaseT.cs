namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleTextBaseT
{
	public ESceneUiSubtitleTextType Type { get; set; }

	public ISceneUiSubtitleTextBaseT()
	{
		Type = ESceneUiSubtitleTextType.Flow;
	}
}

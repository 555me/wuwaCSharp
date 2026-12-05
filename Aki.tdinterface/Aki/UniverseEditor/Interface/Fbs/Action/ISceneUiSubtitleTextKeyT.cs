namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleTextKeyT
{
	public ESceneUiSubtitleTextType Type { get; set; }

	public string TextKey { get; set; }

	public ISceneUiSubtitleTextKeyT()
	{
		Type = ESceneUiSubtitleTextType.Flow;
		TextKey = null;
	}
}

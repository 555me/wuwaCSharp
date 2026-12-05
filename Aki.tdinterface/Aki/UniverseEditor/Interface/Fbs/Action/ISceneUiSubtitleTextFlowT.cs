namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleTextFlowT
{
	public ESceneUiSubtitleTextType Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public ISceneUiSubtitleTextFlowT()
	{
		Type = ESceneUiSubtitleTextType.Flow;
		Flow = null;
	}
}

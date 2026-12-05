namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextGuideUiT
{
	public ESceneTextType Type { get; set; }

	public ISceneTextGuideUiScaleConfigT ScaleConfig { get; set; }

	public ISceneTextGuideUiContentT Content { get; set; }

	public ISceneTextGuideUiT()
	{
		Type = ESceneTextType.SubtitleWithVoice;
		ScaleConfig = null;
		Content = null;
	}
}

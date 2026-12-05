using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextSubtitleWithVoiceT
{
	public ESceneTextType Type { get; set; }

	public IPlayFlowT Content { get; set; }

	public int FontSize { get; set; }

	public float BoxWidth { get; set; }

	public float BoxHeight { get; set; }

	public float Duration { get; set; }

	public bool AutoHide { get; set; }

	public ESceneTextFadeInEffect FadeInEffect { get; set; }

	public ESceneTextFadeOutEffect FadeOutEffect { get; set; }

	public byte NullMask { get; set; }

	public ISceneTextSubtitleWithVoiceT()
	{
		Type = ESceneTextType.SubtitleWithVoice;
		Content = null;
		FontSize = 0;
		BoxWidth = 0f;
		BoxHeight = 0f;
		Duration = 0f;
		AutoHide = false;
		FadeInEffect = ESceneTextFadeInEffect.None;
		FadeOutEffect = ESceneTextFadeOutEffect.None;
		NullMask = 0;
	}
}

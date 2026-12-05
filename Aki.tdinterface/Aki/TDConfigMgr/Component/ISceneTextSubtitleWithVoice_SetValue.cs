using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextSubtitleWithVoice_SetValue
{
	public ESceneTextType Type;

	public PlayFlow Content;

	public int FontSize;

	public float BoxWidth;

	public float BoxHeight;

	public float? Duration;

	public bool? AutoHide;

	public ESceneTextFadeInEffect? FadeInEffect;

	public ESceneTextFadeOutEffect? FadeOutEffect;
}

using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiStylePlayPianoOfLevelDT
{
	public EUiStyleTypeOfLevelD Type { get; set; }

	public IVector2T Position { get; set; }

	public IVector2T TextBoxSize { get; set; }

	public int FontSize { get; set; }

	public float Duration { get; set; }

	public EPlayPianoFadeInEffect FadeInEffect { get; set; }

	public EPlayPianoFadeOutEffect FadeOutEffect { get; set; }

	public byte NullMask { get; set; }

	public IUiStylePlayPianoOfLevelDT()
	{
		Type = EUiStyleTypeOfLevelD.GiantSubtitle;
		Position = null;
		TextBoxSize = null;
		FontSize = 0;
		Duration = 0f;
		FadeInEffect = EPlayPianoFadeInEffect.None;
		FadeOutEffect = EPlayPianoFadeOutEffect.None;
		NullMask = 0;
	}
}

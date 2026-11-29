using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupYuanChengArtTextT
{
	public ETransitionPopupArtTextType Type { get; set; }

	public IVector2T Position { get; set; }

	public string Texture { get; set; }

	public string SubtitleText { get; set; }

	public ITransitionPopupYuanChengArtTextT()
	{
		Type = ETransitionPopupArtTextType.YuanCheng;
		Position = null;
		Texture = null;
		SubtitleText = null;
	}
}

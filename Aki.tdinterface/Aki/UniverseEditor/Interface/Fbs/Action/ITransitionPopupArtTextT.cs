namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupArtTextT
{
	public ETransitionPopupStyleType Type { get; set; }

	public ITransitionPopupYuanChengArtTextT ArtTextType { get; set; }

	public ITransitionPopupArtTextT()
	{
		Type = ETransitionPopupStyleType.LeftTopTip;
		ArtTextType = null;
	}
}

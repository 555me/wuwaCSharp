namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupLeftTopTipT
{
	public ETransitionPopupStyleType Type { get; set; }

	public string TitleText { get; set; }

	public string ContentText { get; set; }

	public ITransitionPopupLeftTopTipT()
	{
		Type = ETransitionPopupStyleType.LeftTopTip;
		TitleText = null;
		ContentText = null;
	}
}

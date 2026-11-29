namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupLeftBottomTransitionT
{
	public ETransitionPopupStyleType Type { get; set; }

	public string TitleText { get; set; }

	public string ContentText { get; set; }

	public ITransitionPopupLeftBottomTransitionT()
	{
		Type = ETransitionPopupStyleType.LeftTopTip;
		TitleText = null;
		ContentText = null;
	}
}

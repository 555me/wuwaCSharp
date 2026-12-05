namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupStyleT
{
	public ETransitionPopupStyleType Type { get; set; }

	public ITransitionPopupStyleT()
	{
		Type = ETransitionPopupStyleType.LeftTopTip;
	}
}

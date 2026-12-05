using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupLeftBottomTransition : ITransitionPopupStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupLeftBottomTransition Instance;

	public override ETransitionPopupStyleType Type => (ETransitionPopupStyleType)Instance.Type;

	public virtual string? TitleText => Instance.TitleText;

	public virtual string? ContentText => Instance.ContentText;

	public static ITransitionPopupLeftBottomTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupLeftBottomTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupLeftBottomTransition
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupLeftTopTip : ITransitionPopupStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupLeftTopTip Instance;

	public override ETransitionPopupStyleType Type => (ETransitionPopupStyleType)Instance.Type;

	public virtual string? TitleText => Instance.TitleText;

	public virtual string? ContentText => Instance.ContentText;

	public static ITransitionPopupLeftTopTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupLeftTopTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupLeftTopTip
		{
			Instance = instance.Value
		};
	}
}

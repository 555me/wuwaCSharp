using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupStyle Instance;

	public virtual ETransitionPopupStyleType Type => (ETransitionPopupStyleType)Instance.Type;

	public static ITransitionPopupStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupStyle
		{
			Instance = instance.Value
		};
	}
}

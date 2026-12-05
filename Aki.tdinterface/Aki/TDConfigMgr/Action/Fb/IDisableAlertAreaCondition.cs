using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableAlertAreaCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaCondition Instance;

	public virtual EDisableAlertAreaCondition Type => (EDisableAlertAreaCondition)Instance.Type;

	public static IDisableAlertAreaCondition Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableAlertAreaCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableAlertAreaCondition
		{
			Instance = instance.Value
		};
	}
}

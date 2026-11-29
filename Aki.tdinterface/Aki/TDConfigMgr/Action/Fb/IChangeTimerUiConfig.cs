using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeTimerUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeTimerUiConfig Instance;

	public virtual EChangeTimerUiType UiType => (EChangeTimerUiType)Instance.UiType;

	public static IChangeTimerUiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeTimerUiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeTimerUiConfig
		{
			Instance = instance.Value
		};
	}
}

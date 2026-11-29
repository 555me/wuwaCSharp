using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITimerUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITimerUiConfig Instance;

	public virtual ETimerUiType UiType => (ETimerUiType)Instance.UiType;

	public virtual string? TidTitle => Instance.TidTitle;

	public virtual string? EdTidTitle => null;

	public static ITimerUiConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITimerUiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimerUiConfig
		{
			Instance = instance.Value
		};
	}
}

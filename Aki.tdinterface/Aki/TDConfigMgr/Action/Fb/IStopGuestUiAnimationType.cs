using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopGuestUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestUiAnimationType Instance;

	public virtual EGuestUiAnimationType Type => (EGuestUiAnimationType)Instance.Type;

	public static IStopGuestUiAnimationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestUiAnimationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopGuestUiAnimationType
		{
			Instance = instance.Value
		};
	}
}

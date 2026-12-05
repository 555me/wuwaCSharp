using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayGuestUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestUiAnimationType Instance;

	public virtual EGuestUiAnimationType Type => (EGuestUiAnimationType)Instance.Type;

	public static IPlayGuestUiAnimationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestUiAnimationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayGuestUiAnimationType
		{
			Instance = instance.Value
		};
	}
}

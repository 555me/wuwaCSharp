using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGuestOperateUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGuestOperateUiAnimationType Instance;

	public virtual EGuestOperateUiAnimation Type => (EGuestOperateUiAnimation)Instance.Type;

	public static IGuestOperateUiAnimationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IGuestOperateUiAnimationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGuestOperateUiAnimationType
		{
			Instance = instance.Value
		};
	}
}

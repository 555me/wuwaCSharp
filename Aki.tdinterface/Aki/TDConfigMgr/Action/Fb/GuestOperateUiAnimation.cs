using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class GuestOperateUiAnimation : ActionParams
{
	private IGuestOperateUiAnimation Instance;

	private Aki.TDConfigMgr.Action.IGuestOperateUiAnimationType _UiAnimationConfigCache;

	private bool _UiAnimationConfigInited;

	public virtual Aki.TDConfigMgr.Action.IGuestOperateUiAnimationType UiAnimationConfig
	{
		get
		{
			if (_UiAnimationConfigInited)
			{
				return _UiAnimationConfigCache;
			}
			_UiAnimationConfigInited = true;
			_UiAnimationConfigCache = ActionReadHelper.ReadGuestOperateUiAnimation_UiAnimationConfig(Instance);
			return _UiAnimationConfigCache;
		}
	}

	public static GuestOperateUiAnimation Create(IGuestOperateUiAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GuestOperateUiAnimation
		{
			Instance = instance.Value
		};
	}
}

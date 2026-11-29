using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopGuestUiAnimation : IGuestOperateUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestUiAnimation Instance;

	private IStopGuestCartethyia? _StopGuestUiAnimationCache;

	private bool _StopGuestUiAnimationInited;

	public override EGuestOperateUiAnimation Type => (EGuestOperateUiAnimation)Instance.Type;

	public virtual IStopGuestCartethyia StopGuestUiAnimation
	{
		get
		{
			if (_StopGuestUiAnimationInited)
			{
				return _StopGuestUiAnimationCache;
			}
			_StopGuestUiAnimationInited = true;
			_StopGuestUiAnimationCache = IStopGuestCartethyia.Create(Instance.StopGuestUiAnimation);
			return _StopGuestUiAnimationCache;
		}
	}

	public static IStopGuestUiAnimation Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestUiAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopGuestUiAnimation
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayGuestUiAnimation : IGuestOperateUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestUiAnimation Instance;

	private IPlayGuestCartethyia? _PlayGuestUiAnimationCache;

	private bool _PlayGuestUiAnimationInited;

	public override EGuestOperateUiAnimation Type => (EGuestOperateUiAnimation)Instance.Type;

	public virtual IPlayGuestCartethyia PlayGuestUiAnimation
	{
		get
		{
			if (_PlayGuestUiAnimationInited)
			{
				return _PlayGuestUiAnimationCache;
			}
			_PlayGuestUiAnimationInited = true;
			_PlayGuestUiAnimationCache = IPlayGuestCartethyia.Create(Instance.PlayGuestUiAnimation);
			return _PlayGuestUiAnimationCache;
		}
	}

	public static IPlayGuestUiAnimation Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestUiAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayGuestUiAnimation
		{
			Instance = instance.Value
		};
	}
}

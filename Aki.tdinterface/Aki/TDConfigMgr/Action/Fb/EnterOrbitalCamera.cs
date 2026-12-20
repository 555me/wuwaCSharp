using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterOrbitalCamera : ActionParams
{
	private IEnterOrbitalCamera Instance;

	private Aki.TDConfigMgr.Action.IEnterOrbitalCameraType _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.IEnterOrbitalCameraType Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadEnterOrbitalCamera_Option(Instance);
			return _OptionCache;
		}
	}

	public virtual bool? IsDisableControlCamera
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsDisableControlCamera;
		}
	}

	public static EnterOrbitalCamera Create(IEnterOrbitalCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnterOrbitalCamera
		{
			Instance = instance.Value
		};
	}
}

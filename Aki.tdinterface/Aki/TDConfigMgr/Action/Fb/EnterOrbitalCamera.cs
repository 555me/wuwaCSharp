using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterOrbitalCamera : ActionParams
{
	private IEnterOrbitalCamera Instance;

	private IEnterOrbitalCameraControlByMove? _OptionCache;

	private bool _OptionInited;

	public virtual IEnterOrbitalCameraControlByMove Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IEnterOrbitalCameraControlByMove.Create(Instance.Option);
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

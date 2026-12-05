using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterOrbitalCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterOrbitalCamera? FbInstance;

	protected EnterOrbitalCamera_SetValue? PocoInterface;

	private IEnterOrbitalCameraControlByMove _OptionCache;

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
			if (FbInstance != null)
			{
				_OptionCache = IEnterOrbitalCameraControlByMove.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	public virtual bool? IsDisableControlCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableControlCamera;
			}
			return PocoInterface?.IsDisableControlCamera;
		}
		set
		{
			GetOrCreatePoco().IsDisableControlCamera = value;
		}
	}

	private EnterOrbitalCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnterOrbitalCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnterOrbitalCamera_SetValue());
	}

	public static EnterOrbitalCamera Create(Aki.TDConfigMgr.Action.Fb.EnterOrbitalCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnterOrbitalCamera
		{
			FbInstance = instance
		};
	}

	public static EnterOrbitalCamera CreateFromSetValue(EnterOrbitalCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnterOrbitalCamera
		{
			PocoInterface = value
		};
	}

	public EnterOrbitalCamera_SetValue ToSetValue()
	{
		return new EnterOrbitalCamera_SetValue
		{
			Option = Option,
			IsDisableControlCamera = IsDisableControlCamera
		};
	}
}

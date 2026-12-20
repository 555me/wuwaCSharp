using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterOrbitalCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterOrbitalCamera? FbInstance;

	protected EnterOrbitalCamera_SetValue? PocoInterface;

	public virtual IEnterOrbitalCameraType Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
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
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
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

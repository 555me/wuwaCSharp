using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AdjustPlayerCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AdjustPlayerCamera? FbInstance;

	protected AdjustPlayerCamera_SetValue? PocoInterface;

	public virtual IAdjustPlayerCameraType Option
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

	private AdjustPlayerCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new AdjustPlayerCamera_SetValue());
	}

	public static AdjustPlayerCamera Create(Aki.TDConfigMgr.Action.Fb.AdjustPlayerCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AdjustPlayerCamera
		{
			FbInstance = instance
		};
	}

	public static AdjustPlayerCamera CreateFromSetValue(AdjustPlayerCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AdjustPlayerCamera
		{
			PocoInterface = value
		};
	}

	public AdjustPlayerCamera_SetValue ToSetValue()
	{
		return new AdjustPlayerCamera_SetValue
		{
			Option = Option
		};
	}
}

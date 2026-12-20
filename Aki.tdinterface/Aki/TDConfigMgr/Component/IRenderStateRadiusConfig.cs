using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderStateRadiusConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IRenderStateRadiusConfig? FbInstance;

	protected IRenderStateRadiusConfig_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float? TransitionDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionDuration;
			}
			return PocoInterface?.TransitionDuration;
		}
		set
		{
			GetOrCreatePoco().TransitionDuration = value;
		}
	}

	private IRenderStateRadiusConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRenderStateRadiusConfig_SetValue());
	}

	public static IRenderStateRadiusConfig Create(Aki.TDConfigMgr.Component.Fb.IRenderStateRadiusConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderStateRadiusConfig
		{
			FbInstance = instance
		};
	}

	public static IRenderStateRadiusConfig CreateFromSetValue(IRenderStateRadiusConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderStateRadiusConfig
		{
			PocoInterface = value
		};
	}

	public IRenderStateRadiusConfig_SetValue ToSetValue()
	{
		return new IRenderStateRadiusConfig_SetValue
		{
			State = State,
			Radius = Radius,
			TransitionDuration = TransitionDuration
		};
	}
}

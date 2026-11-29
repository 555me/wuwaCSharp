using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IScanTraceEffect
{
	protected Aki.TDConfigMgr.Component.Fb.IScanTraceEffect? FbInstance;

	protected IScanTraceEffect_SetValue? PocoInterface;

	public virtual string Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
		}
	}

	public virtual int Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private IScanTraceEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IScanTraceEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IScanTraceEffect_SetValue());
	}

	public static IScanTraceEffect Create(Aki.TDConfigMgr.Component.Fb.IScanTraceEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IScanTraceEffect
		{
			FbInstance = instance
		};
	}

	public static IScanTraceEffect CreateFromSetValue(IScanTraceEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IScanTraceEffect
		{
			PocoInterface = value
		};
	}

	public IScanTraceEffect_SetValue ToSetValue()
	{
		return new IScanTraceEffect_SetValue
		{
			Effect = Effect,
			Target = Target
		};
	}
}

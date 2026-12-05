using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICommonRotationConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ICommonRotationConfig? FbInstance;

	protected ICommonRotationConfig_SetValue? PocoInterface;

	public virtual ERotationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERotationType.Relative;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	public virtual float? Cd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Cd;
			}
			return PocoInterface?.Cd;
		}
		set
		{
			GetOrCreatePoco().Cd = value;
		}
	}

	public virtual string? Curve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Curve;
			}
			return PocoInterface?.Curve;
		}
		set
		{
			GetOrCreatePoco().Curve = value;
		}
	}

	private ICommonRotationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonRotationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonRotationConfig_SetValue());
	}

	public static ICommonRotationConfig Create(Aki.TDConfigMgr.Component.Fb.ICommonRotationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonRotationConfig
		{
			FbInstance = instance
		};
	}

	public static ICommonRotationConfig CreateFromSetValue(ICommonRotationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonRotationConfig
		{
			PocoInterface = value
		};
	}

	public ICommonRotationConfig_SetValue ToSetValue()
	{
		return new ICommonRotationConfig_SetValue
		{
			Type = Type,
			Time = Time,
			Cd = Cd,
			Curve = Curve
		};
	}
}

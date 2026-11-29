using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRoleInhalation : IInhalationPerformanceType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRoleInhalation? FbInstance;

	protected new IRoleInhalation_SetValue? PocoInterface;

	public override EInhalationPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInhalationPerformanceType.Role;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleInhalation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleInhalation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleInhalation_SetValue());
	}

	public static IRoleInhalation Create(Aki.TDConfigMgr.Component.Fb.IRoleInhalation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleInhalation
		{
			FbInstance = instance
		};
	}

	public static IRoleInhalation CreateFromSetValue(IRoleInhalation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleInhalation
		{
			PocoInterface = value
		};
	}

	public new IRoleInhalation_SetValue ToSetValue()
	{
		return new IRoleInhalation_SetValue
		{
			Type = Type
		};
	}
}

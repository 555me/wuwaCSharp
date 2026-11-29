using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRepPerfBase
{
	protected Aki.TDConfigMgr.Component.Fb.IStateRepPerfBase? FbInstance;

	protected IStateRepPerfBase_SetValue? PocoInterface;

	public virtual EStateRepPerfType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStateRepPerfType.SkillId;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IStateRepPerfBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRepPerfBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRepPerfBase_SetValue());
	}

	public static IStateRepPerfBase Create(Aki.TDConfigMgr.Component.Fb.IStateRepPerfBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRepPerfBase
		{
			FbInstance = instance
		};
	}

	public static IStateRepPerfBase CreateFromSetValue(IStateRepPerfBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRepPerfBase
		{
			PocoInterface = value
		};
	}

	public IStateRepPerfBase_SetValue ToSetValue()
	{
		return new IStateRepPerfBase_SetValue
		{
			Type = Type
		};
	}
}

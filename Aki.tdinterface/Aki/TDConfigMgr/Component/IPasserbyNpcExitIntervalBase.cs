using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcExitIntervalBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitIntervalBase? FbInstance;

	protected IPasserbyNpcExitIntervalBase_SetValue? PocoInterface;

	public virtual EPasserbyNpcExitIntervalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcExitIntervalType.PerNpcRandom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPasserbyNpcExitIntervalBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcExitIntervalBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcExitIntervalBase_SetValue());
	}

	public static IPasserbyNpcExitIntervalBase Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcExitIntervalBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcExitIntervalBase
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcExitIntervalBase CreateFromSetValue(IPasserbyNpcExitIntervalBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcExitIntervalBase
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcExitIntervalBase_SetValue ToSetValue()
	{
		return new IPasserbyNpcExitIntervalBase_SetValue
		{
			Type = Type
		};
	}
}

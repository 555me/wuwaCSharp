using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAtomicProcessBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IAtomicProcessBase? FbInstance;

	protected IAtomicProcessBase_SetValue? PocoInterface;

	public virtual EAtomicProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAtomicProcess.StoveCoreFall;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAtomicProcessBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAtomicProcessBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAtomicProcessBase_SetValue());
	}

	public static IAtomicProcessBase Create(Aki.TDConfigMgr.Quest.Fb.IAtomicProcessBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAtomicProcessBase
		{
			FbInstance = instance
		};
	}

	public static IAtomicProcessBase CreateFromSetValue(IAtomicProcessBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAtomicProcessBase
		{
			PocoInterface = value
		};
	}

	public IAtomicProcessBase_SetValue ToSetValue()
	{
		return new IAtomicProcessBase_SetValue
		{
			Type = Type
		};
	}
}

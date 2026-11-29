using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhaledPerformance
{
	protected Aki.TDConfigMgr.Component.Fb.IInhaledPerformance? FbInstance;

	protected IInhaledPerformance_SetValue? PocoInterface;

	public virtual float InhaledTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhaledTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InhaledTime;
		}
		set
		{
			GetOrCreatePoco().InhaledTime = value;
		}
	}

	private IInhaledPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhaledPerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhaledPerformance_SetValue());
	}

	public static IInhaledPerformance Create(Aki.TDConfigMgr.Component.Fb.IInhaledPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhaledPerformance
		{
			FbInstance = instance
		};
	}

	public static IInhaledPerformance CreateFromSetValue(IInhaledPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhaledPerformance
		{
			PocoInterface = value
		};
	}

	public IInhaledPerformance_SetValue ToSetValue()
	{
		return new IInhaledPerformance_SetValue
		{
			InhaledTime = InhaledTime
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITimeScaleType
{
	protected Aki.TDConfigMgr.Action.Fb.ITimeScaleType? FbInstance;

	protected ITimeScaleType_SetValue? PocoInterface;

	public virtual ETimeScaleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScaleType.Global;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITimeScaleType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScaleType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScaleType_SetValue());
	}

	public static ITimeScaleType Create(Aki.TDConfigMgr.Action.Fb.ITimeScaleType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScaleType
		{
			FbInstance = instance
		};
	}

	public static ITimeScaleType CreateFromSetValue(ITimeScaleType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScaleType
		{
			PocoInterface = value
		};
	}

	public ITimeScaleType_SetValue ToSetValue()
	{
		return new ITimeScaleType_SetValue
		{
			Type = Type
		};
	}
}

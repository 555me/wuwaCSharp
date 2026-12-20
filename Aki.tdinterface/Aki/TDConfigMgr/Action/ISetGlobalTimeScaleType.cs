using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetGlobalTimeScaleType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetGlobalTimeScaleType? FbInstance;

	protected ISetGlobalTimeScaleType_SetValue? PocoInterface;

	public virtual ESetTimeScaleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetTimeScaleType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetGlobalTimeScaleType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISetGlobalTimeScaleType_SetValue());
	}

	public static ISetGlobalTimeScaleType Create(Aki.TDConfigMgr.Action.Fb.ISetGlobalTimeScaleType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetGlobalTimeScaleType
		{
			FbInstance = instance
		};
	}

	public static ISetGlobalTimeScaleType CreateFromSetValue(ISetGlobalTimeScaleType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetGlobalTimeScaleType
		{
			PocoInterface = value
		};
	}

	public ISetGlobalTimeScaleType_SetValue ToSetValue()
	{
		return new ISetGlobalTimeScaleType_SetValue
		{
			Type = Type
		};
	}
}

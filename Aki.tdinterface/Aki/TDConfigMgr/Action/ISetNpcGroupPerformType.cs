using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcGroupPerformType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetNpcGroupPerformType? FbInstance;

	protected ISetNpcGroupPerformType_SetValue? PocoInterface;

	public virtual ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetNpcGroupPerformType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcGroupPerformType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcGroupPerformType_SetValue());
	}

	public static ISetNpcGroupPerformType Create(Aki.TDConfigMgr.Action.Fb.ISetNpcGroupPerformType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcGroupPerformType
		{
			FbInstance = instance
		};
	}

	public static ISetNpcGroupPerformType CreateFromSetValue(ISetNpcGroupPerformType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcGroupPerformType
		{
			PocoInterface = value
		};
	}

	public ISetNpcGroupPerformType_SetValue ToSetValue()
	{
		return new ISetNpcGroupPerformType_SetValue
		{
			Type = Type
		};
	}
}

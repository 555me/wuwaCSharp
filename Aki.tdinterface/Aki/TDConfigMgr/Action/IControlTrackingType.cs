using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlTrackingType
{
	protected Aki.TDConfigMgr.Action.Fb.IControlTrackingType? FbInstance;

	protected IControlTrackingType_SetValue? PocoInterface;

	public virtual EControlTrackingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlTrackingType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IControlTrackingType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlTrackingType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlTrackingType_SetValue());
	}

	public static IControlTrackingType Create(Aki.TDConfigMgr.Action.Fb.IControlTrackingType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlTrackingType
		{
			FbInstance = instance
		};
	}

	public static IControlTrackingType CreateFromSetValue(IControlTrackingType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlTrackingType
		{
			PocoInterface = value
		};
	}

	public IControlTrackingType_SetValue ToSetValue()
	{
		return new IControlTrackingType_SetValue
		{
			Type = Type
		};
	}
}

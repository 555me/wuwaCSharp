using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrastructureItemDeliveryType
{
	protected Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryType? FbInstance;

	protected IInfrastructureItemDeliveryType_SetValue? PocoInterface;

	public virtual EInfrastructureItemDeliveryType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInfrastructureItemDeliveryType.Observatory;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInfrastructureItemDeliveryType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrastructureItemDeliveryType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrastructureItemDeliveryType_SetValue());
	}

	public static IInfrastructureItemDeliveryType Create(Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryType
		{
			FbInstance = instance
		};
	}

	public static IInfrastructureItemDeliveryType CreateFromSetValue(IInfrastructureItemDeliveryType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryType
		{
			PocoInterface = value
		};
	}

	public IInfrastructureItemDeliveryType_SetValue ToSetValue()
	{
		return new IInfrastructureItemDeliveryType_SetValue
		{
			Type = Type
		};
	}
}

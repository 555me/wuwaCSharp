using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrastructureItemDeliveryObservatory : IInfrastructureItemDeliveryType
{
	protected new Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryObservatory? FbInstance;

	protected new IInfrastructureItemDeliveryObservatory_SetValue? PocoInterface;

	public override EInfrastructureItemDeliveryType Type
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

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IInfrastructureItemDeliveryObservatory_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrastructureItemDeliveryObservatory 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrastructureItemDeliveryObservatory_SetValue());
	}

	public static IInfrastructureItemDeliveryObservatory Create(Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryObservatory? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryObservatory
		{
			FbInstance = instance
		};
	}

	public static IInfrastructureItemDeliveryObservatory CreateFromSetValue(IInfrastructureItemDeliveryObservatory_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryObservatory
		{
			PocoInterface = value
		};
	}

	public new IInfrastructureItemDeliveryObservatory_SetValue ToSetValue()
	{
		return new IInfrastructureItemDeliveryObservatory_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}

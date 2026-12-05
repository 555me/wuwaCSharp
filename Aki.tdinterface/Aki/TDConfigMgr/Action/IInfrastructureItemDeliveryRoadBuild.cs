using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrastructureItemDeliveryRoadBuild : IInfrastructureItemDeliveryType
{
	protected new Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryRoadBuild? FbInstance;

	protected new IInfrastructureItemDeliveryRoadBuild_SetValue? PocoInterface;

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

	private IInfrastructureItemDeliveryRoadBuild_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrastructureItemDeliveryRoadBuild 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrastructureItemDeliveryRoadBuild_SetValue());
	}

	public static IInfrastructureItemDeliveryRoadBuild Create(Aki.TDConfigMgr.Action.Fb.IInfrastructureItemDeliveryRoadBuild? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryRoadBuild
		{
			FbInstance = instance
		};
	}

	public static IInfrastructureItemDeliveryRoadBuild CreateFromSetValue(IInfrastructureItemDeliveryRoadBuild_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryRoadBuild
		{
			PocoInterface = value
		};
	}

	public new IInfrastructureItemDeliveryRoadBuild_SetValue ToSetValue()
	{
		return new IInfrastructureItemDeliveryRoadBuild_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}

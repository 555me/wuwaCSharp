using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDestroySummonedVehicle : IDestroySummonedEntitiesType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDestroySummonedVehicle? FbInstance;

	protected new IDestroySummonedVehicle_SetValue? PocoInterface;

	public override ESummonEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESummonEntityType.Vehicle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string TemplateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TemplateId;
		}
		set
		{
			GetOrCreatePoco().TemplateId = value;
		}
	}

	private IDestroySummonedVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroySummonedVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroySummonedVehicle_SetValue());
	}

	public static IDestroySummonedVehicle Create(Aki.TDConfigMgr.Action.Fb.IDestroySummonedVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroySummonedVehicle
		{
			FbInstance = instance
		};
	}

	public static IDestroySummonedVehicle CreateFromSetValue(IDestroySummonedVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroySummonedVehicle
		{
			PocoInterface = value
		};
	}

	public new IDestroySummonedVehicle_SetValue ToSetValue()
	{
		return new IDestroySummonedVehicle_SetValue
		{
			Type = Type,
			TemplateId = TemplateId
		};
	}
}

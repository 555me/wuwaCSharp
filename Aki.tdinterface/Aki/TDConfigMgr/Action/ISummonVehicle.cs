using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISummonVehicle : ISummonEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISummonVehicle? FbInstance;

	protected new ISummonVehicle_SetValue? PocoInterface;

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

	public virtual string TemplateId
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

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private ISummonVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISummonVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISummonVehicle_SetValue());
	}

	public static ISummonVehicle Create(Aki.TDConfigMgr.Action.Fb.ISummonVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISummonVehicle
		{
			FbInstance = instance
		};
	}

	public static ISummonVehicle CreateFromSetValue(ISummonVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISummonVehicle
		{
			PocoInterface = value
		};
	}

	public new ISummonVehicle_SetValue ToSetValue()
	{
		return new ISummonVehicle_SetValue
		{
			Type = Type,
			TemplateId = TemplateId,
			PositionEntityId = PositionEntityId
		};
	}
}

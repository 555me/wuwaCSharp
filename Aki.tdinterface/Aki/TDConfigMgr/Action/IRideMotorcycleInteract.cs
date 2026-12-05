using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRideMotorcycleInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRideMotorcycleInteract? FbInstance;

	protected new IRideMotorcycleInteract_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MotorcycleEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MotorcycleEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MotorcycleEntityId;
		}
		set
		{
			GetOrCreatePoco().MotorcycleEntityId = value;
		}
	}

	private IRideMotorcycleInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRideMotorcycleInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRideMotorcycleInteract_SetValue());
	}

	public static IRideMotorcycleInteract Create(Aki.TDConfigMgr.Action.Fb.IRideMotorcycleInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRideMotorcycleInteract
		{
			FbInstance = instance
		};
	}

	public static IRideMotorcycleInteract CreateFromSetValue(IRideMotorcycleInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRideMotorcycleInteract
		{
			PocoInterface = value
		};
	}

	public new IRideMotorcycleInteract_SetValue ToSetValue()
	{
		return new IRideMotorcycleInteract_SetValue
		{
			Type = Type,
			MotorcycleEntityId = MotorcycleEntityId
		};
	}
}

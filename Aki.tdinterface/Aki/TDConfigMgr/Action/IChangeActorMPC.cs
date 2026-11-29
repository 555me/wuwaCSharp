using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeActorMPC : IModifyMaterialConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeActorMPC? FbInstance;

	protected new IChangeActorMPC_SetValue? PocoInterface;

	public override EModifyActorMaterialType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModifyActorMaterialType.ChangeMaterialData;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string MpcData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MpcData;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MpcData;
		}
		set
		{
			GetOrCreatePoco().MpcData = value;
		}
	}

	private IChangeActorMPC_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeActorMPC 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeActorMPC_SetValue());
	}

	public static IChangeActorMPC Create(Aki.TDConfigMgr.Action.Fb.IChangeActorMPC? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeActorMPC
		{
			FbInstance = instance
		};
	}

	public static IChangeActorMPC CreateFromSetValue(IChangeActorMPC_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeActorMPC
		{
			PocoInterface = value
		};
	}

	public new IChangeActorMPC_SetValue ToSetValue()
	{
		return new IChangeActorMPC_SetValue
		{
			Type = Type,
			MpcData = MpcData
		};
	}
}

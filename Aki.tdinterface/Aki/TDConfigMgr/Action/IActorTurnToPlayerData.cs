using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnToPlayerData : IActorTurnToData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorTurnToPlayerData? FbInstance;

	protected new IActorTurnToPlayerData_SetValue? PocoInterface;

	public override EActorTurnToMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorTurnToMode.Talker;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActorTurnToPlayerData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnToPlayerData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnToPlayerData_SetValue());
	}

	public static IActorTurnToPlayerData Create(Aki.TDConfigMgr.Action.Fb.IActorTurnToPlayerData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnToPlayerData
		{
			FbInstance = instance
		};
	}

	public static IActorTurnToPlayerData CreateFromSetValue(IActorTurnToPlayerData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnToPlayerData
		{
			PocoInterface = value
		};
	}

	public new IActorTurnToPlayerData_SetValue ToSetValue()
	{
		return new IActorTurnToPlayerData_SetValue
		{
			Type = Type
		};
	}
}

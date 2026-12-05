using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtPlayerData : IActorLookAtLockable
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtPlayerData? FbInstance;

	protected new IActorLookAtPlayerData_SetValue? PocoInterface;

	public override EActorLookAtMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorLookAtMode.Talker;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? Lock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Lock;
			}
			return PocoInterface?.Lock;
		}
		set
		{
			GetOrCreatePoco().Lock = value;
		}
	}

	private IActorLookAtPlayerData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtPlayerData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtPlayerData_SetValue());
	}

	public static IActorLookAtPlayerData Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtPlayerData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtPlayerData
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtPlayerData CreateFromSetValue(IActorLookAtPlayerData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtPlayerData
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtPlayerData_SetValue ToSetValue()
	{
		return new IActorLookAtPlayerData_SetValue
		{
			Type = Type,
			Lock = Lock
		};
	}
}

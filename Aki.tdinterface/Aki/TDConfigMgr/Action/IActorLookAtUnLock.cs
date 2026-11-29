using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtUnLock : IActorLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtUnLock? FbInstance;

	protected new IActorLookAtUnLock_SetValue? PocoInterface;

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

	private IActorLookAtUnLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtUnLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtUnLock_SetValue());
	}

	public static IActorLookAtUnLock Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtUnLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtUnLock
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtUnLock CreateFromSetValue(IActorLookAtUnLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtUnLock
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtUnLock_SetValue ToSetValue()
	{
		return new IActorLookAtUnLock_SetValue
		{
			Type = Type
		};
	}
}

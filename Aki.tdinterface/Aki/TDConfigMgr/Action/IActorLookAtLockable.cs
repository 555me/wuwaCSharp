using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtLockable : IActorLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtLockable? FbInstance;

	protected new IActorLookAtLockable_SetValue? PocoInterface;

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

	public virtual bool? Lock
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

	private IActorLookAtLockable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtLockable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtLockable_SetValue());
	}

	public static IActorLookAtLockable Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtLockable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtLockable
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtLockable CreateFromSetValue(IActorLookAtLockable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtLockable
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtLockable_SetValue ToSetValue()
	{
		return new IActorLookAtLockable_SetValue
		{
			Type = Type,
			Lock = Lock
		};
	}
}

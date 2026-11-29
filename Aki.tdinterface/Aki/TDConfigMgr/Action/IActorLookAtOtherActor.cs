using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtOtherActor : IActorLookAtLockable
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtOtherActor? FbInstance;

	protected new IActorLookAtOtherActor_SetValue? PocoInterface;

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

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	private IActorLookAtOtherActor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtOtherActor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtOtherActor_SetValue());
	}

	public static IActorLookAtOtherActor Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtOtherActor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtOtherActor
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtOtherActor CreateFromSetValue(IActorLookAtOtherActor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtOtherActor
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtOtherActor_SetValue ToSetValue()
	{
		return new IActorLookAtOtherActor_SetValue
		{
			Type = Type,
			Lock = Lock,
			ActorIndex = ActorIndex
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAt? FbInstance;

	protected IActorLookAt_SetValue? PocoInterface;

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

	public virtual IActorLookAtData Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual float? LookAtSpeedRate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LookAtSpeedRate;
			}
			return PocoInterface?.LookAtSpeedRate;
		}
		set
		{
			GetOrCreatePoco().LookAtSpeedRate = value;
		}
	}

	private IActorLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAt_SetValue());
	}

	public static IActorLookAt Create(Aki.TDConfigMgr.Action.Fb.IActorLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAt
		{
			FbInstance = instance
		};
	}

	public static IActorLookAt CreateFromSetValue(IActorLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAt
		{
			PocoInterface = value
		};
	}

	public IActorLookAt_SetValue ToSetValue()
	{
		return new IActorLookAt_SetValue
		{
			ActorIndex = ActorIndex,
			Target = Target,
			DelayTime = DelayTime,
			LookAtSpeedRate = LookAtSpeedRate
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnTo : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorTurnTo? FbInstance;

	protected IActorTurnTo_SetValue? PocoInterface;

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

	public virtual IActorTurnToData Target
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

	public virtual bool? UseLookAtForSmallAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseLookAtForSmallAngle;
			}
			return PocoInterface?.UseLookAtForSmallAngle;
		}
		set
		{
			GetOrCreatePoco().UseLookAtForSmallAngle = value;
		}
	}

	public virtual bool? UpdatePosCache
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpdatePosCache;
			}
			return PocoInterface?.UpdatePosCache;
		}
		set
		{
			GetOrCreatePoco().UpdatePosCache = value;
		}
	}

	private IActorTurnTo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnTo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnTo_SetValue());
	}

	public static IActorTurnTo Create(Aki.TDConfigMgr.Action.Fb.IActorTurnTo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnTo
		{
			FbInstance = instance
		};
	}

	public static IActorTurnTo CreateFromSetValue(IActorTurnTo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnTo
		{
			PocoInterface = value
		};
	}

	public IActorTurnTo_SetValue ToSetValue()
	{
		return new IActorTurnTo_SetValue
		{
			ActorIndex = ActorIndex,
			Target = Target,
			DelayTime = DelayTime,
			UseLookAtForSmallAngle = UseLookAtForSmallAngle,
			UpdatePosCache = UpdatePosCache
		};
	}
}

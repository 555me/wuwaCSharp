using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmoteStop : IActorFxEmoteType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStop? FbInstance;

	protected new IActorFxEmoteStop_SetValue? PocoInterface;

	public override EActorFxEmoteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorFxEmoteType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IActorFxEmoteStopSubType StopType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopType;
			}
			return PocoInterface?.StopType;
		}
		set
		{
			GetOrCreatePoco().StopType = value;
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

	private IActorFxEmoteStop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmoteStop 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmoteStop_SetValue());
	}

	public static IActorFxEmoteStop Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmoteStop
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmoteStop CreateFromSetValue(IActorFxEmoteStop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmoteStop
		{
			PocoInterface = value
		};
	}

	public new IActorFxEmoteStop_SetValue ToSetValue()
	{
		return new IActorFxEmoteStop_SetValue
		{
			Type = Type,
			StopType = StopType,
			DelayTime = DelayTime
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmoteStopSubType
{
	protected Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopSubType? FbInstance;

	protected IActorFxEmoteStopSubType_SetValue? PocoInterface;

	public virtual EActorFxEmoteStopSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorFxEmoteStopSubType.StopAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActorFxEmoteStopSubType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmoteStopSubType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmoteStopSubType_SetValue());
	}

	public static IActorFxEmoteStopSubType Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopSubType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmoteStopSubType
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmoteStopSubType CreateFromSetValue(IActorFxEmoteStopSubType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmoteStopSubType
		{
			PocoInterface = value
		};
	}

	public IActorFxEmoteStopSubType_SetValue ToSetValue()
	{
		return new IActorFxEmoteStopSubType_SetValue
		{
			Type = Type
		};
	}
}

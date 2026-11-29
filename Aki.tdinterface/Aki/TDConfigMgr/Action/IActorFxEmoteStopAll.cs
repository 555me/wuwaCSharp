using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmoteStopAll : IActorFxEmoteStopSubType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopAll? FbInstance;

	protected new IActorFxEmoteStopAll_SetValue? PocoInterface;

	public override EActorFxEmoteStopSubType Type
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

	private IActorFxEmoteStopAll_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmoteStopAll 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmoteStopAll_SetValue());
	}

	public static IActorFxEmoteStopAll Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmoteStopAll? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmoteStopAll
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmoteStopAll CreateFromSetValue(IActorFxEmoteStopAll_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmoteStopAll
		{
			PocoInterface = value
		};
	}

	public new IActorFxEmoteStopAll_SetValue ToSetValue()
	{
		return new IActorFxEmoteStopAll_SetValue
		{
			Type = Type
		};
	}
}

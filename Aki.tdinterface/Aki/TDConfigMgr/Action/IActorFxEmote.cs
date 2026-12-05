using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmote
{
	protected Aki.TDConfigMgr.Action.Fb.IActorFxEmote? FbInstance;

	protected IActorFxEmote_SetValue? PocoInterface;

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

	public virtual IActorFxEmoteType FxEmote
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FxEmote;
			}
			return PocoInterface?.FxEmote;
		}
		set
		{
			GetOrCreatePoco().FxEmote = value;
		}
	}

	private IActorFxEmote_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmote 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmote_SetValue());
	}

	public static IActorFxEmote Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmote? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmote
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmote CreateFromSetValue(IActorFxEmote_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmote
		{
			PocoInterface = value
		};
	}

	public IActorFxEmote_SetValue ToSetValue()
	{
		return new IActorFxEmote_SetValue
		{
			ActorIndex = ActorIndex,
			FxEmote = FxEmote
		};
	}
}

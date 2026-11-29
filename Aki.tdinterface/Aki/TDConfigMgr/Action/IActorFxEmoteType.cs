using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmoteType
{
	protected Aki.TDConfigMgr.Action.Fb.IActorFxEmoteType? FbInstance;

	protected IActorFxEmoteType_SetValue? PocoInterface;

	public virtual EActorFxEmoteType Type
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

	private IActorFxEmoteType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmoteType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmoteType_SetValue());
	}

	public static IActorFxEmoteType Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmoteType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmoteType
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmoteType CreateFromSetValue(IActorFxEmoteType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmoteType
		{
			PocoInterface = value
		};
	}

	public IActorFxEmoteType_SetValue ToSetValue()
	{
		return new IActorFxEmoteType_SetValue
		{
			Type = Type
		};
	}
}

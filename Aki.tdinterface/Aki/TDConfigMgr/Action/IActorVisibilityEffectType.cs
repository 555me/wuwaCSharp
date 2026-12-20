using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorVisibilityEffectType
{
	protected Aki.TDConfigMgr.Action.Fb.IActorVisibilityEffectType? FbInstance;

	protected IActorVisibilityEffectType_SetValue? PocoInterface;

	public virtual EActorVisibilityEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorVisibilityEffectType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActorVisibilityEffectType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IActorVisibilityEffectType_SetValue());
	}

	public static IActorVisibilityEffectType Create(Aki.TDConfigMgr.Action.Fb.IActorVisibilityEffectType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorVisibilityEffectType
		{
			FbInstance = instance
		};
	}

	public static IActorVisibilityEffectType CreateFromSetValue(IActorVisibilityEffectType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorVisibilityEffectType
		{
			PocoInterface = value
		};
	}

	public IActorVisibilityEffectType_SetValue ToSetValue()
	{
		return new IActorVisibilityEffectType_SetValue
		{
			Type = Type
		};
	}
}

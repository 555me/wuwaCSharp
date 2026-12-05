using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorVisibilityEffectDefault : IActorVisibilityEffectType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorVisibilityEffectDefault? FbInstance;

	protected new IActorVisibilityEffectDefault_SetValue? PocoInterface;

	public override EActorVisibilityEffectType Type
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

	private IActorVisibilityEffectDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorVisibilityEffectDefault 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorVisibilityEffectDefault_SetValue());
	}

	public static IActorVisibilityEffectDefault Create(Aki.TDConfigMgr.Action.Fb.IActorVisibilityEffectDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorVisibilityEffectDefault
		{
			FbInstance = instance
		};
	}

	public static IActorVisibilityEffectDefault CreateFromSetValue(IActorVisibilityEffectDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorVisibilityEffectDefault
		{
			PocoInterface = value
		};
	}

	public new IActorVisibilityEffectDefault_SetValue ToSetValue()
	{
		return new IActorVisibilityEffectDefault_SetValue
		{
			Type = Type
		};
	}
}

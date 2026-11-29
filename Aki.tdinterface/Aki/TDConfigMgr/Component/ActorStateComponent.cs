using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ActorStateComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ActorStateComponent? FbInstance;

	protected new ActorStateComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string InitState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.InitState;
		}
		set
		{
			GetOrCreatePoco().InitState = value;
		}
	}

	private ActorStateComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ActorStateComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ActorStateComponent_SetValue());
	}

	public static ActorStateComponent Create(Aki.TDConfigMgr.Component.Fb.ActorStateComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActorStateComponent
		{
			FbInstance = instance
		};
	}

	public static ActorStateComponent CreateFromSetValue(ActorStateComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ActorStateComponent
		{
			PocoInterface = value
		};
	}

	public new ActorStateComponent_SetValue ToSetValue()
	{
		return new ActorStateComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			InitState = InitState
		};
	}
}

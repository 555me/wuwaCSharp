using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleEntityElementalAbility : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleEntityElementalAbility? FbInstance;

	protected ToggleEntityElementalAbility_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	private ToggleEntityElementalAbility_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleEntityElementalAbility 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleEntityElementalAbility_SetValue());
	}

	public static ToggleEntityElementalAbility Create(Aki.TDConfigMgr.Action.Fb.ToggleEntityElementalAbility? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleEntityElementalAbility
		{
			FbInstance = instance
		};
	}

	public static ToggleEntityElementalAbility CreateFromSetValue(ToggleEntityElementalAbility_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleEntityElementalAbility
		{
			PocoInterface = value
		};
	}

	public ToggleEntityElementalAbility_SetValue ToSetValue()
	{
		return new ToggleEntityElementalAbility_SetValue
		{
			EntityId = EntityId,
			Enable = Enable
		};
	}
}

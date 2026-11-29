using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHookLockInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHookLockInteract? FbInstance;

	protected new IHookLockInteract_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private IHookLockInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookLockInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookLockInteract_SetValue());
	}

	public static IHookLockInteract Create(Aki.TDConfigMgr.Action.Fb.IHookLockInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookLockInteract
		{
			FbInstance = instance
		};
	}

	public static IHookLockInteract CreateFromSetValue(IHookLockInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookLockInteract
		{
			PocoInterface = value
		};
	}

	public new IHookLockInteract_SetValue ToSetValue()
	{
		return new IHookLockInteract_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}

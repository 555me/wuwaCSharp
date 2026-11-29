using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IKiteHookInteract : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IKiteHookInteract? FbInstance;

	protected new IKiteHookInteract_SetValue? PocoInterface;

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

	private IKiteHookInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKiteHookInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKiteHookInteract_SetValue());
	}

	public static IKiteHookInteract Create(Aki.TDConfigMgr.Action.Fb.IKiteHookInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKiteHookInteract
		{
			FbInstance = instance
		};
	}

	public static IKiteHookInteract CreateFromSetValue(IKiteHookInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKiteHookInteract
		{
			PocoInterface = value
		};
	}

	public new IKiteHookInteract_SetValue ToSetValue()
	{
		return new IKiteHookInteract_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}

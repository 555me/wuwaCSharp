using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMonsterNpcInteractTriggerHook : IMonsterNpcInteractConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteractTriggerHook? FbInstance;

	protected new IMonsterNpcInteractTriggerHook_SetValue? PocoInterface;

	public override EMonsterNpcInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterNpcInteractType.TriggerHook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int HookEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HookEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HookEntityId;
		}
		set
		{
			GetOrCreatePoco().HookEntityId = value;
		}
	}

	private IMonsterNpcInteractTriggerHook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractTriggerHook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractTriggerHook_SetValue());
	}

	public static IMonsterNpcInteractTriggerHook Create(Aki.TDConfigMgr.Action.Fb.IMonsterNpcInteractTriggerHook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractTriggerHook
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractTriggerHook CreateFromSetValue(IMonsterNpcInteractTriggerHook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractTriggerHook
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteractTriggerHook_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractTriggerHook_SetValue
		{
			Type = Type,
			HookEntityId = HookEntityId
		};
	}
}

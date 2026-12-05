using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RecoverDurability : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RecoverDurability? FbInstance;

	protected RecoverDurability_SetValue? PocoInterface;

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

	private RecoverDurability_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RecoverDurability 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RecoverDurability_SetValue());
	}

	public static RecoverDurability Create(Aki.TDConfigMgr.Action.Fb.RecoverDurability? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RecoverDurability
		{
			FbInstance = instance
		};
	}

	public static RecoverDurability CreateFromSetValue(RecoverDurability_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RecoverDurability
		{
			PocoInterface = value
		};
	}

	public RecoverDurability_SetValue ToSetValue()
	{
		return new RecoverDurability_SetValue
		{
			EntityId = EntityId
		};
	}
}

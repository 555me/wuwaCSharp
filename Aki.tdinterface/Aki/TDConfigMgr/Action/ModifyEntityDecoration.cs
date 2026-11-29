using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ModifyEntityDecoration : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ModifyEntityDecoration? FbInstance;

	protected ModifyEntityDecoration_SetValue? PocoInterface;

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

	public virtual IEntityDecorationConfig Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ModifyEntityDecoration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ModifyEntityDecoration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ModifyEntityDecoration_SetValue());
	}

	public static ModifyEntityDecoration Create(Aki.TDConfigMgr.Action.Fb.ModifyEntityDecoration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ModifyEntityDecoration
		{
			FbInstance = instance
		};
	}

	public static ModifyEntityDecoration CreateFromSetValue(ModifyEntityDecoration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ModifyEntityDecoration
		{
			PocoInterface = value
		};
	}

	public ModifyEntityDecoration_SetValue ToSetValue()
	{
		return new ModifyEntityDecoration_SetValue
		{
			EntityId = EntityId,
			Config = Config
		};
	}
}

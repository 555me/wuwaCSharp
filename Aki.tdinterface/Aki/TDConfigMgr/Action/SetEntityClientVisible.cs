using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetEntityClientVisible : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetEntityClientVisible? FbInstance;

	protected SetEntityClientVisible_SetValue? PocoInterface;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual bool Visible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Visible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Visible;
		}
		set
		{
			GetOrCreatePoco().Visible = value;
		}
	}

	private SetEntityClientVisible_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetEntityClientVisible 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetEntityClientVisible_SetValue());
	}

	public static SetEntityClientVisible Create(Aki.TDConfigMgr.Action.Fb.SetEntityClientVisible? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetEntityClientVisible
		{
			FbInstance = instance
		};
	}

	public static SetEntityClientVisible CreateFromSetValue(SetEntityClientVisible_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetEntityClientVisible
		{
			PocoInterface = value
		};
	}

	public SetEntityClientVisible_SetValue ToSetValue()
	{
		return new SetEntityClientVisible_SetValue
		{
			EntityIds = EntityIds,
			Visible = Visible
		};
	}
}

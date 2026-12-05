using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetEntityClientVisibleSave : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetEntityClientVisibleSave? FbInstance;

	protected SetEntityClientVisibleSave_SetValue? PocoInterface;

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

	private SetEntityClientVisibleSave_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetEntityClientVisibleSave 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetEntityClientVisibleSave_SetValue());
	}

	public static SetEntityClientVisibleSave Create(Aki.TDConfigMgr.Action.Fb.SetEntityClientVisibleSave? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetEntityClientVisibleSave
		{
			FbInstance = instance
		};
	}

	public static SetEntityClientVisibleSave CreateFromSetValue(SetEntityClientVisibleSave_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetEntityClientVisibleSave
		{
			PocoInterface = value
		};
	}

	public SetEntityClientVisibleSave_SetValue ToSetValue()
	{
		return new SetEntityClientVisibleSave_SetValue
		{
			EntityIds = EntityIds,
			Visible = Visible
		};
	}
}

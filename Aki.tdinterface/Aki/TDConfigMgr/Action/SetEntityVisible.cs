using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetEntityVisible : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetEntityVisible? FbInstance;

	protected SetEntityVisible_SetValue? PocoInterface;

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

	public virtual bool? PerformDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformDestroy;
			}
			return PocoInterface?.PerformDestroy;
		}
		set
		{
			GetOrCreatePoco().PerformDestroy = value;
		}
	}

	private SetEntityVisible_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetEntityVisible 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetEntityVisible_SetValue());
	}

	public static SetEntityVisible Create(Aki.TDConfigMgr.Action.Fb.SetEntityVisible? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetEntityVisible
		{
			FbInstance = instance
		};
	}

	public static SetEntityVisible CreateFromSetValue(SetEntityVisible_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetEntityVisible
		{
			PocoInterface = value
		};
	}

	public SetEntityVisible_SetValue ToSetValue()
	{
		return new SetEntityVisible_SetValue
		{
			EntityIds = EntityIds,
			Visible = Visible,
			PerformDestroy = PerformDestroy
		};
	}
}

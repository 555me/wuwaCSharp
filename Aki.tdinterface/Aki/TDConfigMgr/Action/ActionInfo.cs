using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ActionInfo
{
	protected Aki.TDConfigMgr.Action.Fb.ActionInfo? FbInstance;

	protected ActionInfo_SetValue? PocoInterface;

	public virtual EAction Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Name;
			}
			if (PocoInterface == null)
			{
				return EAction.Undefined;
			}
			return PocoInterface.Name;
		}
		set
		{
			GetOrCreatePoco().Name = value;
		}
	}

	public virtual bool? Async
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Async;
			}
			return PocoInterface?.Async;
		}
		set
		{
			GetOrCreatePoco().Async = value;
		}
	}

	public virtual ActionParams Params
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Params;
			}
			return PocoInterface?.Params;
		}
		set
		{
			GetOrCreatePoco().Params = value;
		}
	}

	public virtual int? ActionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionId;
			}
			return PocoInterface?.ActionId;
		}
		set
		{
			GetOrCreatePoco().ActionId = value;
		}
	}

	public virtual bool? Disabled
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

	public virtual string? ActionGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionGuid;
			}
			return PocoInterface?.ActionGuid;
		}
		set
		{
			GetOrCreatePoco().ActionGuid = value;
		}
	}

	public virtual float? Timeout
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Timeout;
			}
			return PocoInterface?.Timeout;
		}
		set
		{
			GetOrCreatePoco().Timeout = value;
		}
	}

	public virtual bool? EdLocalDisabled
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdLocalDisabled;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdLocalDisabled = value;
		}
	}

	public virtual string? EdNote
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdNote;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdNote = value;
		}
	}

	private ActionInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ActionInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ActionInfo_SetValue());
	}

	public static ActionInfo Create(Aki.TDConfigMgr.Action.Fb.ActionInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActionInfo
		{
			FbInstance = instance
		};
	}

	public static ActionInfo CreateFromSetValue(ActionInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ActionInfo
		{
			PocoInterface = value
		};
	}

	public ActionInfo_SetValue ToSetValue()
	{
		return new ActionInfo_SetValue
		{
			Name = Name,
			Async = Async,
			Params = Params,
			ActionId = ActionId,
			Disabled = Disabled,
			ActionGuid = ActionGuid,
			Timeout = Timeout,
			EdLocalDisabled = EdLocalDisabled,
			EdNote = EdNote
		};
	}
}

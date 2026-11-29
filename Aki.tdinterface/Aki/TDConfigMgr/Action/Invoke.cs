using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Invoke : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Invoke? FbInstance;

	protected Invoke_SetValue? PocoInterface;

	private ActionInfo _ActionInfoCache;

	private bool _ActionInfoInited;

	public virtual int Who
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Who;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Who;
		}
		set
		{
			GetOrCreatePoco().Who = value;
		}
	}

	public virtual ActionInfo ActionInfo
	{
		get
		{
			if (_ActionInfoInited)
			{
				return _ActionInfoCache;
			}
			_ActionInfoInited = true;
			if (FbInstance != null)
			{
				_ActionInfoCache = ActionInfo.Create(FbInstance.ActionInfo);
			}
			else
			{
				_ActionInfoCache = PocoInterface?.ActionInfo;
			}
			return _ActionInfoCache;
		}
		set
		{
			GetOrCreatePoco().ActionInfo = value;
			_ActionInfoInited = false;
		}
	}

	private Invoke_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Invoke 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Invoke_SetValue());
	}

	public static Invoke Create(Aki.TDConfigMgr.Action.Fb.Invoke? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Invoke
		{
			FbInstance = instance
		};
	}

	public static Invoke CreateFromSetValue(Invoke_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Invoke
		{
			PocoInterface = value
		};
	}

	public Invoke_SetValue ToSetValue()
	{
		return new Invoke_SetValue
		{
			Who = Who,
			ActionInfo = ActionInfo
		};
	}
}

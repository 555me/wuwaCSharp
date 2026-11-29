using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Log : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.Log? FbInstance;

	protected Log_SetValue? PocoInterface;

	public virtual string Level
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Level;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Level;
		}
		set
		{
			GetOrCreatePoco().Level = value;
		}
	}

	public virtual string Content
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Content;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Content;
		}
		set
		{
			GetOrCreatePoco().Content = value;
		}
	}

	private Log_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Log 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Log_SetValue());
	}

	public static Log Create(Aki.TDConfigMgr.Action.Fb.Log? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Log
		{
			FbInstance = instance
		};
	}

	public static Log CreateFromSetValue(Log_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Log
		{
			PocoInterface = value
		};
	}

	public Log_SetValue ToSetValue()
	{
		return new Log_SetValue
		{
			Level = Level,
			Content = Content
		};
	}
}

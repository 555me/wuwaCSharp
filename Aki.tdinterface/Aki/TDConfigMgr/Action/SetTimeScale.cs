using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetTimeScale : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetTimeScale? FbInstance;

	protected SetTimeScale_SetValue? PocoInterface;

	private ISetGlobalTimeScale _ConfigCache;

	private bool _ConfigInited;

	public virtual ISetGlobalTimeScale Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				_ConfigCache = ISetGlobalTimeScale.Create(FbInstance.Config);
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private SetTimeScale_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetTimeScale 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetTimeScale_SetValue());
	}

	public static SetTimeScale Create(Aki.TDConfigMgr.Action.Fb.SetTimeScale? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetTimeScale
		{
			FbInstance = instance
		};
	}

	public static SetTimeScale CreateFromSetValue(SetTimeScale_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetTimeScale
		{
			PocoInterface = value
		};
	}

	public SetTimeScale_SetValue ToSetValue()
	{
		return new SetTimeScale_SetValue
		{
			Config = Config
		};
	}
}

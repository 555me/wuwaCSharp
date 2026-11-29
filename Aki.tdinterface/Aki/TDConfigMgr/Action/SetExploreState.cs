using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetExploreState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetExploreState? FbInstance;

	protected SetExploreState_SetValue? PocoInterface;

	private ITeleControlConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual ITeleControlConfig Config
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
				_ConfigCache = ITeleControlConfig.Create(FbInstance.Config);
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

	private SetExploreState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetExploreState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetExploreState_SetValue());
	}

	public static SetExploreState Create(Aki.TDConfigMgr.Action.Fb.SetExploreState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetExploreState
		{
			FbInstance = instance
		};
	}

	public static SetExploreState CreateFromSetValue(SetExploreState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetExploreState
		{
			PocoInterface = value
		};
	}

	public SetExploreState_SetValue ToSetValue()
	{
		return new SetExploreState_SetValue
		{
			Config = Config
		};
	}
}

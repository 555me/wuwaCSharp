using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetSpineAnimation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetSpineAnimation? FbInstance;

	protected SetSpineAnimation_SetValue? PocoInterface;

	private IPlaySpineAnimation _ConfigCache;

	private bool _ConfigInited;

	public virtual IPlaySpineAnimation Config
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
				_ConfigCache = IPlaySpineAnimation.Create(FbInstance.Config);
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

	private SetSpineAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetSpineAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetSpineAnimation_SetValue());
	}

	public static SetSpineAnimation Create(Aki.TDConfigMgr.Action.Fb.SetSpineAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetSpineAnimation
		{
			FbInstance = instance
		};
	}

	public static SetSpineAnimation CreateFromSetValue(SetSpineAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetSpineAnimation
		{
			PocoInterface = value
		};
	}

	public SetSpineAnimation_SetValue ToSetValue()
	{
		return new SetSpineAnimation_SetValue
		{
			Config = Config
		};
	}
}

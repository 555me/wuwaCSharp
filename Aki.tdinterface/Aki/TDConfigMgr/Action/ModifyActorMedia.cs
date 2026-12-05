using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ModifyActorMedia : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ModifyActorMedia? FbInstance;

	protected ModifyActorMedia_SetValue? PocoInterface;

	private IChangeMediaPlayDa _ConfigCache;

	private bool _ConfigInited;

	public virtual IChangeMediaPlayDa Config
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
				_ConfigCache = IChangeMediaPlayDa.Create(FbInstance.Config);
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

	private ModifyActorMedia_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ModifyActorMedia 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ModifyActorMedia_SetValue());
	}

	public static ModifyActorMedia Create(Aki.TDConfigMgr.Action.Fb.ModifyActorMedia? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ModifyActorMedia
		{
			FbInstance = instance
		};
	}

	public static ModifyActorMedia CreateFromSetValue(ModifyActorMedia_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ModifyActorMedia
		{
			PocoInterface = value
		};
	}

	public ModifyActorMedia_SetValue ToSetValue()
	{
		return new ModifyActorMedia_SetValue
		{
			Config = Config
		};
	}
}

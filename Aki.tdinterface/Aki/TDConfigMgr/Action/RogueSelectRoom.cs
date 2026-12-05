using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RogueSelectRoom : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RogueSelectRoom? FbInstance;

	protected RogueSelectRoom_SetValue? PocoInterface;

	private IRogueRoleSelectRoom _ConfigCache;

	private bool _ConfigInited;

	public virtual IRogueRoleSelectRoom Config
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
				_ConfigCache = IRogueRoleSelectRoom.Create(FbInstance.Config);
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

	private RogueSelectRoom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RogueSelectRoom 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RogueSelectRoom_SetValue());
	}

	public static RogueSelectRoom Create(Aki.TDConfigMgr.Action.Fb.RogueSelectRoom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RogueSelectRoom
		{
			FbInstance = instance
		};
	}

	public static RogueSelectRoom CreateFromSetValue(RogueSelectRoom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RogueSelectRoom
		{
			PocoInterface = value
		};
	}

	public RogueSelectRoom_SetValue ToSetValue()
	{
		return new RogueSelectRoom_SetValue
		{
			Config = Config
		};
	}
}

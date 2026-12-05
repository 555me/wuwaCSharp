using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsChangePlayerName : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsChangePlayerName? FbInstance;

	protected ReignsChangePlayerName_SetValue? PocoInterface;

	public virtual string PlayerNameId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerNameId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PlayerNameId;
		}
		set
		{
			GetOrCreatePoco().PlayerNameId = value;
		}
	}

	private ReignsChangePlayerName_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsChangePlayerName 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsChangePlayerName_SetValue());
	}

	public static ReignsChangePlayerName Create(Aki.TDConfigMgr.Action.Fb.ReignsChangePlayerName? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsChangePlayerName
		{
			FbInstance = instance
		};
	}

	public static ReignsChangePlayerName CreateFromSetValue(ReignsChangePlayerName_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsChangePlayerName
		{
			PocoInterface = value
		};
	}

	public ReignsChangePlayerName_SetValue ToSetValue()
	{
		return new ReignsChangePlayerName_SetValue
		{
			PlayerNameId = PlayerNameId
		};
	}
}

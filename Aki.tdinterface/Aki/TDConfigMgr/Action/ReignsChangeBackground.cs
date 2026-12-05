using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsChangeBackground : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsChangeBackground? FbInstance;

	protected ReignsChangeBackground_SetValue? PocoInterface;

	public virtual string Background
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Background;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Background;
		}
		set
		{
			GetOrCreatePoco().Background = value;
		}
	}

	public virtual EReignsBackgroundChangeMode ChangeMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeMode;
			}
			if (PocoInterface == null)
			{
				return EReignsBackgroundChangeMode.Instant;
			}
			return PocoInterface.ChangeMode;
		}
		set
		{
			GetOrCreatePoco().ChangeMode = value;
		}
	}

	private ReignsChangeBackground_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsChangeBackground 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsChangeBackground_SetValue());
	}

	public static ReignsChangeBackground Create(Aki.TDConfigMgr.Action.Fb.ReignsChangeBackground? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsChangeBackground
		{
			FbInstance = instance
		};
	}

	public static ReignsChangeBackground CreateFromSetValue(ReignsChangeBackground_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsChangeBackground
		{
			PocoInterface = value
		};
	}

	public ReignsChangeBackground_SetValue ToSetValue()
	{
		return new ReignsChangeBackground_SetValue
		{
			Background = Background,
			ChangeMode = ChangeMode
		};
	}
}

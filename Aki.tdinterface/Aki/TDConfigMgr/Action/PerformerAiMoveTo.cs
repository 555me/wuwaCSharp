using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PerformerAiMoveTo : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PerformerAiMoveTo? FbInstance;

	protected PerformerAiMoveTo_SetValue? PocoInterface;

	public virtual IPerformerAiMoveConfig Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	public virtual float? StopDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopDistance;
			}
			return PocoInterface?.StopDistance;
		}
		set
		{
			GetOrCreatePoco().StopDistance = value;
		}
	}

	private PerformerAiMoveTo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PerformerAiMoveTo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PerformerAiMoveTo_SetValue());
	}

	public static PerformerAiMoveTo Create(Aki.TDConfigMgr.Action.Fb.PerformerAiMoveTo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PerformerAiMoveTo
		{
			FbInstance = instance
		};
	}

	public static PerformerAiMoveTo CreateFromSetValue(PerformerAiMoveTo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PerformerAiMoveTo
		{
			PocoInterface = value
		};
	}

	public PerformerAiMoveTo_SetValue ToSetValue()
	{
		return new PerformerAiMoveTo_SetValue
		{
			Config = Config,
			StopDistance = StopDistance
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchTrailChainEffectState : ISwitchEffectStateEffectBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchTrailChainEffectState? FbInstance;

	protected new ISwitchTrailChainEffectState_SetValue? PocoInterface;

	public override ESwitchEffectStateEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchEffectStateEffectType.ScreenEffect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	public virtual IBasePos2 Pos
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pos;
			}
			return PocoInterface?.Pos;
		}
		set
		{
			GetOrCreatePoco().Pos = value;
		}
	}

	private ISwitchTrailChainEffectState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchTrailChainEffectState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchTrailChainEffectState_SetValue());
	}

	public static ISwitchTrailChainEffectState Create(Aki.TDConfigMgr.Action.Fb.ISwitchTrailChainEffectState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchTrailChainEffectState
		{
			FbInstance = instance
		};
	}

	public static ISwitchTrailChainEffectState CreateFromSetValue(ISwitchTrailChainEffectState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchTrailChainEffectState
		{
			PocoInterface = value
		};
	}

	public new ISwitchTrailChainEffectState_SetValue ToSetValue()
	{
		return new ISwitchTrailChainEffectState_SetValue
		{
			Type = Type,
			Count = Count,
			Pos = Pos
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchSeason : IClientSetSeasonStateConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchSeason? FbInstance;

	protected new ISwitchSeason_SetValue? PocoInterface;

	public override EClientSetSeasonStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ESeason Season
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Season;
			}
			if (PocoInterface == null)
			{
				return ESeason.Spring;
			}
			return PocoInterface.Season;
		}
		set
		{
			GetOrCreatePoco().Season = value;
		}
	}

	public virtual float TransitionSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TransitionSpeed;
		}
		set
		{
			GetOrCreatePoco().TransitionSpeed = value;
		}
	}

	private ISwitchSeason_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchSeason 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchSeason_SetValue());
	}

	public static ISwitchSeason Create(Aki.TDConfigMgr.Action.Fb.ISwitchSeason? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchSeason
		{
			FbInstance = instance
		};
	}

	public static ISwitchSeason CreateFromSetValue(ISwitchSeason_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchSeason
		{
			PocoInterface = value
		};
	}

	public new ISwitchSeason_SetValue ToSetValue()
	{
		return new ISwitchSeason_SetValue
		{
			Type = Type,
			Season = Season,
			TransitionSpeed = TransitionSpeed
		};
	}
}

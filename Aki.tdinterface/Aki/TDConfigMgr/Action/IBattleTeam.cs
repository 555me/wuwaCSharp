using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleTeam : ITeamType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBattleTeam? FbInstance;

	protected new IBattleTeam_SetValue? PocoInterface;

	public override ETeamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeamType.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBattleTeam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleTeam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleTeam_SetValue());
	}

	public static IBattleTeam Create(Aki.TDConfigMgr.Action.Fb.IBattleTeam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleTeam
		{
			FbInstance = instance
		};
	}

	public static IBattleTeam CreateFromSetValue(IBattleTeam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleTeam
		{
			PocoInterface = value
		};
	}

	public new IBattleTeam_SetValue ToSetValue()
	{
		return new IBattleTeam_SetValue
		{
			Type = Type
		};
	}
}

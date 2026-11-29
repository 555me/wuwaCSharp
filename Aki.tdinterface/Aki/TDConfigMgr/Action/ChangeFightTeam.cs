using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeFightTeam : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeFightTeam? FbInstance;

	protected ChangeFightTeam_SetValue? PocoInterface;

	public virtual int? TeamIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeamIndex;
			}
			return PocoInterface?.TeamIndex;
		}
		set
		{
			GetOrCreatePoco().TeamIndex = value;
		}
	}

	private ChangeFightTeam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeFightTeam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeFightTeam_SetValue());
	}

	public static ChangeFightTeam Create(Aki.TDConfigMgr.Action.Fb.ChangeFightTeam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeFightTeam
		{
			FbInstance = instance
		};
	}

	public static ChangeFightTeam CreateFromSetValue(ChangeFightTeam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeFightTeam
		{
			PocoInterface = value
		};
	}

	public ChangeFightTeam_SetValue ToSetValue()
	{
		return new ChangeFightTeam_SetValue
		{
			TeamIndex = TeamIndex
		};
	}
}

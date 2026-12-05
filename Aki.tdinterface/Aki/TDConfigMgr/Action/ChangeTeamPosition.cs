using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeTeamPosition : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeTeamPosition? FbInstance;

	protected ChangeTeamPosition_SetValue? PocoInterface;

	public virtual int PositionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionId;
		}
		set
		{
			GetOrCreatePoco().PositionId = value;
		}
	}

	public virtual ITeamType? TeamType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeamType;
			}
			return PocoInterface?.TeamType;
		}
		set
		{
			GetOrCreatePoco().TeamType = value;
		}
	}

	private ChangeTeamPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeTeamPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeTeamPosition_SetValue());
	}

	public static ChangeTeamPosition Create(Aki.TDConfigMgr.Action.Fb.ChangeTeamPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeTeamPosition
		{
			FbInstance = instance
		};
	}

	public static ChangeTeamPosition CreateFromSetValue(ChangeTeamPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeTeamPosition
		{
			PocoInterface = value
		};
	}

	public ChangeTeamPosition_SetValue ToSetValue()
	{
		return new ChangeTeamPosition_SetValue
		{
			PositionId = PositionId,
			TeamType = TeamType
		};
	}
}

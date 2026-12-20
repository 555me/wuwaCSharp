using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchTrialCharacterTeamUiEntry : ITrialCharacterTeamUiEntry
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchTrialCharacterTeamUiEntry? FbInstance;

	protected new ISwitchTrialCharacterTeamUiEntry_SetValue? PocoInterface;

	public override int TrialRoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrialRoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrialRoleId;
		}
		set
		{
			GetOrCreatePoco().TrialRoleId = value;
		}
	}

	public virtual int TrialRoleHeadId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrialRoleHeadId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrialRoleHeadId;
		}
		set
		{
			GetOrCreatePoco().TrialRoleHeadId = value;
		}
	}

	private ISwitchTrialCharacterTeamUiEntry_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchTrialCharacterTeamUiEntry_SetValue());
	}

	public static ISwitchTrialCharacterTeamUiEntry Create(Aki.TDConfigMgr.Action.Fb.ISwitchTrialCharacterTeamUiEntry? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUiEntry
		{
			FbInstance = instance
		};
	}

	public static ISwitchTrialCharacterTeamUiEntry CreateFromSetValue(ISwitchTrialCharacterTeamUiEntry_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUiEntry
		{
			PocoInterface = value
		};
	}

	public new ISwitchTrialCharacterTeamUiEntry_SetValue ToSetValue()
	{
		return new ISwitchTrialCharacterTeamUiEntry_SetValue
		{
			TrialRoleId = TrialRoleId,
			TrialRoleHeadId = TrialRoleHeadId
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrialCharacterTeamUiEntry
{
	protected Aki.TDConfigMgr.Action.Fb.ITrialCharacterTeamUiEntry? FbInstance;

	protected ITrialCharacterTeamUiEntry_SetValue? PocoInterface;

	public virtual int TrialRoleId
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

	private ITrialCharacterTeamUiEntry_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITrialCharacterTeamUiEntry_SetValue());
	}

	public static ITrialCharacterTeamUiEntry Create(Aki.TDConfigMgr.Action.Fb.ITrialCharacterTeamUiEntry? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrialCharacterTeamUiEntry
		{
			FbInstance = instance
		};
	}

	public static ITrialCharacterTeamUiEntry CreateFromSetValue(ITrialCharacterTeamUiEntry_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrialCharacterTeamUiEntry
		{
			PocoInterface = value
		};
	}

	public ITrialCharacterTeamUiEntry_SetValue ToSetValue()
	{
		return new ITrialCharacterTeamUiEntry_SetValue
		{
			TrialRoleId = TrialRoleId
		};
	}
}

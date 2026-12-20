using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchTrialCharacterTeamUi : ITrialCharacterTeamUiOperationBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchTrialCharacterTeamUi? FbInstance;

	protected new ISwitchTrialCharacterTeamUi_SetValue? PocoInterface;

	private List<ISwitchTrialCharacterTeamUiEntry> _TeamUiListCache;

	private bool _TeamUiListInited;

	public override ETrialCharacterTeamUiOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrialCharacterTeamUiOperation.Switch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISwitchTrialCharacterTeamUiEntry> TeamUiList
	{
		get
		{
			if (_TeamUiListInited)
			{
				return _TeamUiListCache;
			}
			_TeamUiListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISwitchTrialCharacterTeamUiEntry> teamUiList = FbInstance.TeamUiList;
				if (teamUiList != null)
				{
					_TeamUiListCache = new List<ISwitchTrialCharacterTeamUiEntry>(teamUiList.Count);
					for (int i = 0; i < teamUiList.Count; i++)
					{
						_TeamUiListCache.Add(ISwitchTrialCharacterTeamUiEntry.Create(teamUiList[i]));
					}
				}
			}
			else
			{
				_TeamUiListCache = PocoInterface?.TeamUiList;
			}
			return _TeamUiListCache;
		}
		set
		{
			GetOrCreatePoco().TeamUiList = value;
			_TeamUiListInited = false;
		}
	}

	private ISwitchTrialCharacterTeamUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchTrialCharacterTeamUi_SetValue());
	}

	public static ISwitchTrialCharacterTeamUi Create(Aki.TDConfigMgr.Action.Fb.ISwitchTrialCharacterTeamUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUi
		{
			FbInstance = instance
		};
	}

	public static ISwitchTrialCharacterTeamUi CreateFromSetValue(ISwitchTrialCharacterTeamUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUi
		{
			PocoInterface = value
		};
	}

	public new ISwitchTrialCharacterTeamUi_SetValue ToSetValue()
	{
		return new ISwitchTrialCharacterTeamUi_SetValue
		{
			Type = Type,
			TeamUiList = TeamUiList
		};
	}
}

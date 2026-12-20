using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRestoreTrialCharacterTeamUi : ITrialCharacterTeamUiOperationBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IRestoreTrialCharacterTeamUi? FbInstance;

	protected new IRestoreTrialCharacterTeamUi_SetValue? PocoInterface;

	private List<ITrialCharacterTeamUiEntry> _TeamUiListCache;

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

	public virtual List<ITrialCharacterTeamUiEntry> TeamUiList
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
				List<Aki.TDConfigMgr.Action.Fb.ITrialCharacterTeamUiEntry> teamUiList = FbInstance.TeamUiList;
				if (teamUiList != null)
				{
					_TeamUiListCache = new List<ITrialCharacterTeamUiEntry>(teamUiList.Count);
					for (int i = 0; i < teamUiList.Count; i++)
					{
						_TeamUiListCache.Add(ITrialCharacterTeamUiEntry.Create(teamUiList[i]));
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

	private IRestoreTrialCharacterTeamUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRestoreTrialCharacterTeamUi_SetValue());
	}

	public static IRestoreTrialCharacterTeamUi Create(Aki.TDConfigMgr.Action.Fb.IRestoreTrialCharacterTeamUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRestoreTrialCharacterTeamUi
		{
			FbInstance = instance
		};
	}

	public static IRestoreTrialCharacterTeamUi CreateFromSetValue(IRestoreTrialCharacterTeamUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRestoreTrialCharacterTeamUi
		{
			PocoInterface = value
		};
	}

	public new IRestoreTrialCharacterTeamUi_SetValue ToSetValue()
	{
		return new IRestoreTrialCharacterTeamUi_SetValue
		{
			Type = Type,
			TeamUiList = TeamUiList
		};
	}
}

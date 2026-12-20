using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchTrialCharacterTeamUi : ITrialCharacterTeamUiOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrialCharacterTeamUi Instance;

	private List<ISwitchTrialCharacterTeamUiEntry> _TeamUiListCache;

	private bool _TeamUiListInited;

	public override ETrialCharacterTeamUiOperation Type => (ETrialCharacterTeamUiOperation)Instance.Type;

	public virtual List<ISwitchTrialCharacterTeamUiEntry> TeamUiList
	{
		get
		{
			if (_TeamUiListInited)
			{
				return _TeamUiListCache;
			}
			_TeamUiListInited = true;
			int teamUiListLength = Instance.TeamUiListLength;
			_TeamUiListCache = new List<ISwitchTrialCharacterTeamUiEntry>(teamUiListLength);
			for (int i = 0; i < teamUiListLength; i++)
			{
				_TeamUiListCache.Add(ISwitchTrialCharacterTeamUiEntry.Create(Instance.TeamUiList(i)));
			}
			return _TeamUiListCache;
		}
	}

	public static ISwitchTrialCharacterTeamUi Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchTrialCharacterTeamUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchTrialCharacterTeamUi
		{
			Instance = instance.Value
		};
	}
}

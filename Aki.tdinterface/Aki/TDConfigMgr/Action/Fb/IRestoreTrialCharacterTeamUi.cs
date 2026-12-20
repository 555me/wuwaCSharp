using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRestoreTrialCharacterTeamUi : ITrialCharacterTeamUiOperationBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRestoreTrialCharacterTeamUi Instance;

	private List<ITrialCharacterTeamUiEntry> _TeamUiListCache;

	private bool _TeamUiListInited;

	public override ETrialCharacterTeamUiOperation Type => (ETrialCharacterTeamUiOperation)Instance.Type;

	public virtual List<ITrialCharacterTeamUiEntry> TeamUiList
	{
		get
		{
			if (_TeamUiListInited)
			{
				return _TeamUiListCache;
			}
			_TeamUiListInited = true;
			int teamUiListLength = Instance.TeamUiListLength;
			_TeamUiListCache = new List<ITrialCharacterTeamUiEntry>(teamUiListLength);
			for (int i = 0; i < teamUiListLength; i++)
			{
				_TeamUiListCache.Add(ITrialCharacterTeamUiEntry.Create(Instance.TeamUiList(i)));
			}
			return _TeamUiListCache;
		}
	}

	public static IRestoreTrialCharacterTeamUi Create(Aki.UniverseEditor.Interface.Fbs.Action.IRestoreTrialCharacterTeamUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRestoreTrialCharacterTeamUi
		{
			Instance = instance.Value
		};
	}
}

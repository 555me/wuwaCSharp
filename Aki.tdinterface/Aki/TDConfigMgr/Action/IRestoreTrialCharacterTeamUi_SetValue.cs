using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IRestoreTrialCharacterTeamUi_SetValue
{
	public ETrialCharacterTeamUiOperation Type;

	public List<ITrialCharacterTeamUiEntry> TeamUiList;
}

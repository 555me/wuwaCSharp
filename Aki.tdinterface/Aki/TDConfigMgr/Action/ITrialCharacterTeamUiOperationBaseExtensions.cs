using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public static class ITrialCharacterTeamUiOperationBaseExtensions
{
	public static IReadOnlyList<ITrialCharacterTeamUiEntry> GetTeamUiList(this ITrialCharacterTeamUiOperationBase p)
	{
		if (!(p is IRestoreTrialCharacterTeamUi restoreTrialCharacterTeamUi))
		{
			if (p is ISwitchTrialCharacterTeamUi switchTrialCharacterTeamUi)
			{
				return switchTrialCharacterTeamUi.TeamUiList;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的TeamUiList的字段失败");
		}
		return restoreTrialCharacterTeamUi.TeamUiList;
	}
}

using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class TrackingDisplayRuleBase
{
	public abstract EMissionRuleId Id { get; }

	public abstract bool Enabled { get; }

	public abstract int Priority { get; }

	public abstract EMissionItemView? CustomTypeCheck(IMissionItemViewShowData showData, ETreeTextExpressReason? reason = null);

	public abstract void SortShowData(List<IMissionItemViewShowData> showData);
}

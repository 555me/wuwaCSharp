using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInBattleRecordData
{
	public HashSet<int> BasicBuffRecord = new HashSet<int>();

	public int ProgressPanelBasicBuffCountRecord;

	public void Clear()
	{
		BasicBuffRecord.Clear();
		ProgressPanelBasicBuffCountRecord = 0;
	}
}

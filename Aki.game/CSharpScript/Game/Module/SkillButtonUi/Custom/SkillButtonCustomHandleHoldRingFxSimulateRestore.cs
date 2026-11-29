using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleHoldRingFxSimulateRestore : SkillButtonCustomHandleBase
{
	public override void Refresh()
	{
		if (SkillButtonData != null && Params.Count >= 1 && Params.Count == TagIds.Count)
		{
			SkillButtonData.HoldRingFxRestoreMap = new Dictionary<int, int>();
			for (int i = 0; i < Params.Count; i++)
			{
				SkillButtonData.HoldRingFxRestoreMap.Add(TagIds[i], int.Parse(Params[i]));
			}
			CustomHdModifyMark = true;
			CustomHdMarkFrom = 7;
		}
	}
}

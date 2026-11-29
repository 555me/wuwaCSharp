using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleSharedHoldRingFx : SkillButtonCustomHandleBase
{
	public override void Refresh()
	{
		if (SkillButtonData != null && Params.Count >= 2)
		{
			SkillButtonData.SharedHoldRingFxActions = new EInputAction[Params.Count];
			for (int i = 0; i < Params.Count; i++)
			{
				SkillButtonData.SharedHoldRingFxActions[i] = (EInputAction)(byte)int.Parse(Params[i]);
			}
			CustomHdModifyMark = true;
			CustomHdMarkFrom = 6;
		}
	}
}

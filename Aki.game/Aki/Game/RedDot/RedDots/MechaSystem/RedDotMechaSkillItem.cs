namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaSkillItem : RedDotMechaDevelopBase
{
	protected override bool CheckSkillTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		return MechaSystemModel.Instance.HasMechaSkillItemRedDot(uId);
	}

	protected override bool IsMultiple()
	{
		return true;
	}
}

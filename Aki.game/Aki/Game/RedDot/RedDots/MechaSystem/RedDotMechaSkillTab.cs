namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaSkillTab : RedDotMechaDevelopBase
{
	protected override bool CheckSkillTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (MechaSystemModel.Instance.CanCheckMechaDevelopRedDot(uId))
		{
			return MechaSystemModel.Instance.HasSkillTabRedDot(uId);
		}
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}
}

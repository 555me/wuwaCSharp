namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaModel : RedDotMechaDevelopBase
{
	protected override bool CheckAttributeTabEvents => true;

	protected override bool CheckDiyTabEvents => true;

	protected override bool CheckSkillTabEvents => true;

	protected override bool CheckStuntTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		return MechaSystemModel.Instance.HasMechaModelRedDot(uId);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsStuntTypeRelevant(EMechaStuntType stuntType)
	{
		return true;
	}
}

namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaStuntTab : RedDotMechaDevelopBase
{
	protected override bool CheckStuntTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (MechaSystemModel.Instance.CanCheckMechaDevelopRedDot(uId))
		{
			return MechaSystemModel.Instance.HasStuntTabRedDot(uId);
		}
		return false;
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

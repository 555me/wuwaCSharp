namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaDiyTab : RedDotMechaDevelopBase
{
	protected override bool CheckDiyTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (MechaSystemModel.Instance.CanCheckMechaDevelopRedDot(uId))
		{
			return MechaSystemModel.Instance.HasDiyTabRedDot(uId);
		}
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}
}

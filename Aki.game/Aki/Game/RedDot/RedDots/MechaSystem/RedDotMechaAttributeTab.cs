namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaAttributeTab : RedDotMechaDevelopBase
{
	protected override bool CheckAttributeTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (MechaSystemModel.Instance.CanCheckMechaDevelopRedDot(uId))
		{
			return MechaSystemModel.Instance.HasAttributeTabRedDot(uId);
		}
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}
}

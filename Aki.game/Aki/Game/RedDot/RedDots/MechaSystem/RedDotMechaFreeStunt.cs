namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaFreeStunt : RedDotMechaDevelopBase
{
	protected override bool CheckStuntTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (MechaSystemModel.Instance.CanCheckMechaDevelopRedDot(uId))
		{
			return MechaSystemModel.Instance.HasStuntTypeRedDot(uId, EMechaStuntType.FreeStunt);
		}
		return false;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsStuntTypeRelevant(EMechaStuntType stuntType)
	{
		return stuntType == EMechaStuntType.FreeStunt;
	}
}

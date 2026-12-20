namespace Aki.Game.RedDot.RedDots.MechaSystem;

public class RedDotMechaFreeStuntItem : RedDotMechaDevelopBase
{
	protected override bool CheckStuntTabEvents => true;

	protected override bool OnCheck(int uId = 0)
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop))
		{
			return MechaSystemModel.Instance.HasStuntRedDot(EMechaStuntType.FreeStunt, uId);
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

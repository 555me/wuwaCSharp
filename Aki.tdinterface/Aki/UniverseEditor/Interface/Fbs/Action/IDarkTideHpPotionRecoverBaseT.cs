namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideHpPotionRecoverBaseT
{
	public EDarkTideHpPotionRecoverType Type { get; set; }

	public IDarkTideHpPotionRecoverBaseT()
	{
		Type = EDarkTideHpPotionRecoverType.RefillFull;
	}
}

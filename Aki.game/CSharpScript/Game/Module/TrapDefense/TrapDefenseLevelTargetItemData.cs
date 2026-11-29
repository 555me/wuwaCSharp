namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelTargetItemData : ITrapDefenseLevelTargetItemData
{
	public ITrapDefenseLevelTargetInfo Info { get; set; }

	public int TargetValue { get; set; }

	public int TargetStar { get; set; }

	public bool IsFinish { get; set; }
}

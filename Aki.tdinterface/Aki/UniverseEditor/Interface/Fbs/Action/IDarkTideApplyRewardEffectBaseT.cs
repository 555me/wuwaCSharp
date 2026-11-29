namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideApplyRewardEffectBaseT
{
	public EDarkTideApplyRewardEffectType Type { get; set; }

	public IDarkTideApplyRewardEffectBaseT()
	{
		Type = EDarkTideApplyRewardEffectType.RefreshDyingCount;
	}
}

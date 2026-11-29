using AkiClient.Game.Aki.Render.RuntimeBP.Effect;

public class EffectInfo
{
	public BP_EffectActor_C Effect;

	public int EffectId;

	public bool IsPlaying;

	public bool IsInheritTimeDilation;

	public EffectInfo(BP_EffectActor_C effect, bool isInheritTimeDilation)
	{
		Effect = effect;
		IsInheritTimeDilation = isInheritTimeDilation;
	}
}

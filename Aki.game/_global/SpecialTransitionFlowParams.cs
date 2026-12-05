public class SpecialTransitionFlowParams : ISpecialTransitionFlowParams
{
	public IFadeEffect? FadeInEffect { get; set; }

	public IFadeEffect? FadeOutEffect { get; set; }

	public float? KeepTime { get; set; }
}

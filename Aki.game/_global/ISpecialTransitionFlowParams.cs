public interface ISpecialTransitionFlowParams
{
	IFadeEffect? FadeInEffect { get; set; }

	IFadeEffect? FadeOutEffect { get; set; }

	float? KeepTime { get; set; }
}

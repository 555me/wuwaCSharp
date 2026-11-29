using System;

public class FadeEffect : IFadeEffect
{
	public Nullable FadeColor { get; set; }

	public float? FadeInTime { get; set; }

	public float? FadeOutTime { get; set; }

	public string? ScreenEffect { get; set; }
}

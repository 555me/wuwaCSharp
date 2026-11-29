using System;

public interface IFadeEffect
{
	Nullable FadeColor { get; set; }

	float? FadeInTime { get; set; }

	float? FadeOutTime { get; set; }

	string? ScreenEffect { get; set; }
}

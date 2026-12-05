using System;

public interface IVisionNewRecommendPreviewViewOpenParam
{
	VisionNewRecommendProxy Proxy { get; set; }

	Action? OnApplySuccess { get; set; }
}

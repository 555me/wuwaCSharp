using System;

public class VisionNewRecommendPreviewViewOpenParam : IVisionNewRecommendPreviewViewOpenParam
{
	public VisionNewRecommendProxy Proxy { get; set; }

	public Action? OnApplySuccess { get; set; }
}

using UnrealEngine;

public interface ISurvivorsRogueParallaxItem
{
	UUIItem Item { get; set; }

	float InitPosY { get; set; }

	float ParallaxFactor { get; set; }
}

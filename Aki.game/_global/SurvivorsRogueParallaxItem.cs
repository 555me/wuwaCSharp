using UnrealEngine;

public class SurvivorsRogueParallaxItem : ISurvivorsRogueParallaxItem
{
	public UUIItem Item { get; set; }

	public float InitPosY { get; set; }

	public float ParallaxFactor { get; set; }
}

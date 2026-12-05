using UnrealEngine;

public class ParallaxItem : IParallaxItem
{
	public UUIItem Item { get; set; }

	public float InitPosY { get; set; }

	public float ParallaxSub { get; set; }
}

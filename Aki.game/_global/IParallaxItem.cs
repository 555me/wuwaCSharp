using UnrealEngine;

public interface IParallaxItem
{
	UUIItem Item { get; }

	float InitPosY { get; }

	float ParallaxSub { get; }
}

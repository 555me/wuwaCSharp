using UnrealEngine;

public class DetectStateSphere
{
	public readonly Vector Offset = Vector.Create();

	public readonly Vector CurrentPosition = Vector.Create();

	public readonly Vector LastFramePosition = Vector.Create();

	public readonly UTraceSphereElement SphereElement;

	public DetectStateSphere(UTraceSphereElement sphereElement)
	{
		SphereElement = sphereElement;
	}
}

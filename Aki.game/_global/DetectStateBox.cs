using UnrealEngine;

public class DetectStateBox
{
	public Vector Offset = Vector.Create();

	public Vector CurrentPosition = Vector.Create();

	public Vector LastFramePosition = Vector.Create();

	public readonly UTraceBoxElement BoxElement;

	public DetectStateBox(UTraceBoxElement boxElement)
	{
		BoxElement = boxElement;
	}
}

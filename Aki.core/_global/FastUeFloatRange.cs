using UnrealEngine;

public class FastUeFloatRange
{
	public double LowerBoundValue;

	public double UpperBoundValue;

	public ERangeBoundTypes LowerBoundType;

	public ERangeBoundTypes UpperBoundType;

	public FastUeFloatRange(FFloatRange range)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		LowerBoundValue = range.LowerBound.Value;
		UpperBoundValue = range.UpperBound.Value;
		LowerBoundType = TEnumAsByte<ERangeBoundTypes>.op_Implicit(range.LowerBound.Type);
		UpperBoundType = TEnumAsByte<ERangeBoundTypes>.op_Implicit(range.UpperBound.Type);
	}
}

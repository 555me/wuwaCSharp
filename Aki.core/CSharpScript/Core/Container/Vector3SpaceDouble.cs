using System;
using UnrealEngine;

namespace CSharpScript.Core.Container;

public class Vector3SpaceDouble : IGraphSpace<FVectorDouble>
{
	public double DistSquared(FVectorDouble a, FVectorDouble b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		double num = a.X - b.X;
		double num2 = a.Y - b.Y;
		double num3 = a.Z - b.Z;
		return num * num + num2 * num2 + num3 * num3;
	}

	public double DistSquaredPointToSegment(FVectorDouble point, FVectorDouble segmentStart, FVectorDouble segmentEnd)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		double num = segmentEnd.X - segmentStart.X;
		double num2 = segmentEnd.Y - segmentStart.Y;
		double num3 = segmentEnd.Z - segmentStart.Z;
		double num4 = point.X - segmentStart.X;
		double num5 = point.Y - segmentStart.Y;
		double num6 = point.Z - segmentStart.Z;
		double num7 = num * num + num2 * num2 + num3 * num3;
		double num8 = 0.0;
		if (num7 > 0.0)
		{
			num8 = (num4 * num + num5 * num2 + num6 * num3) / num7;
			num8 = Math.Max(0.0, Math.Min(1.0, num8));
		}
		double num9 = num4 - num * num8;
		double num10 = num5 - num2 * num8;
		double num11 = num6 - num3 * num8;
		return num9 * num9 + num10 * num10 + num11 * num11;
	}
}

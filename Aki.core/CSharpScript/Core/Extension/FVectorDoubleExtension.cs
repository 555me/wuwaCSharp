using UnrealEngine;

namespace CSharpScript.Core.Extension;

public static class FVectorDoubleExtension
{
	public static FVectorDouble Lerp(this FVectorDouble from, FVectorDouble to, double alpha)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		double num;
		if (alpha < 0.0)
		{
			num = 0.0;
		}
		else
		{
			num = ((alpha < 1.0) ? alpha : 1.0);
		}
		FVectorDouble val = (ref to) - (ref from);
		FVectorDouble val2 = (ref val) * num;
		return (ref from) + (ref val2);
	}
}

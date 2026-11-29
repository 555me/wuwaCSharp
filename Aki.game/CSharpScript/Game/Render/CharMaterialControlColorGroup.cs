using System;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlColorGroup
{
	public FKuroCurveLinearColor? End;

	public FKuroCurveLinearColor? Loop;

	public FKuroCurveLinearColor? Start;

	public Nullable EndConstant;

	public Nullable LoopConstant;

	public Nullable StartConstant;

	public CharMaterialControlColorGroup(FKuroCurveLinearColor end, FKuroCurveLinearColor loop, FKuroCurveLinearColor start)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (end.bUseCurve)
		{
			End = end;
		}
		else
		{
			EndConstant = end.Constant;
		}
		if (loop.bUseCurve)
		{
			Loop = loop;
		}
		else
		{
			LoopConstant = loop.Constant;
		}
		if (start.bUseCurve)
		{
			Start = start;
		}
		else
		{
			StartConstant = start.Constant;
		}
	}
}

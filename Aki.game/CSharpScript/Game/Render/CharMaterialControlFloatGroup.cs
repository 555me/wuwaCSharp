using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlFloatGroup
{
	public FKuroCurveFloat? End;

	public FKuroCurveFloat? Loop;

	public FKuroCurveFloat? Start;

	public float? EndConstant;

	public float? LoopConstant;

	public float? StartConstant;

	public CharMaterialControlFloatGroup(FKuroCurveFloat end, FKuroCurveFloat loop, FKuroCurveFloat start)
	{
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

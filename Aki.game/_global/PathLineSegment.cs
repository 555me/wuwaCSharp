using System;

internal class PathLineSegment
{
	public Vector Start = Vector.Create();

	public Vector Direct = Vector.Create();

	public double Length;

	private double[] Min = new double[3];

	private double[] Max = new double[3];

	public PathLineSegment(Vector start, Vector end)
	{
		Start.DeepCopy(start);
		end.Subtraction(start, Direct);
		Length = Direct.Size();
		if (Length > 1E-08)
		{
			Direct.DivisionEqual(Length);
		}
		else
		{
			Direct.Reset();
		}
		Min[0] = Math.Min(start[0], end[0]);
		Min[1] = Math.Min(start[1], end[1]);
		Min[2] = Math.Min(start[2], end[2]);
		Max[0] = Math.Max(start[0], end[0]);
		Max[1] = Math.Max(start[1], end[1]);
		Max[2] = Math.Max(start[2], end[2]);
	}

	public double FindNearestLocation(Vector point, Vector outVect, double distSquared)
	{
		if (!PossibleInDistSquared(point, distSquared))
		{
			return distSquared;
		}
		point.Subtraction(Start, CharacterAiComponent.TmpVector);
		double num = Math.Clamp(CharacterAiComponent.TmpVector.DotProduct(Direct), 0.0, Length);
		Direct.Multiply(num, CharacterAiComponent.TmpVector);
		CharacterAiComponent.TmpVector.AdditionEqual(Start);
		double num2 = Vector.DistSquared(CharacterAiComponent.TmpVector, point);
		if (num2 > distSquared)
		{
			return distSquared;
		}
		outVect.DeepCopy(CharacterAiComponent.TmpVector);
		return num2;
	}

	public bool PossibleInDistSquared(Vector point, double distSquared)
	{
		double num = 0.0;
		for (int i = 0; i < 3; i++)
		{
			if (point[i] < Min[i])
			{
				num += MathUtils.Instance.Square(Min[i] - point[i]);
			}
			else if (point[i] > Max[i])
			{
				num += MathUtils.Instance.Square(Max[i] - point[i]);
			}
		}
		return num < distSquared;
	}
}

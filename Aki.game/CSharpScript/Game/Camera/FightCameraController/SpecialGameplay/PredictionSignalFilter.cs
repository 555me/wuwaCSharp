using System;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PredictionSignalFilter
{
	private const double DirectionCos = 0.866;

	public readonly Vector Value = Vector.Create();

	public readonly Vector Direction = Vector.Create();

	public readonly Vector Sum = Vector.Create();

	private double Elapsed;

	private int Samples;

	private readonly Vector TmpVector = Vector.Create();

	public void Reset()
	{
		Value.Set(0.0, 0.0, 0.0);
		ClearWindow();
	}

	public void ClearWindow()
	{
		Elapsed = 0.0;
		Samples = 0;
		Sum.Set(0.0, 0.0, 0.0);
	}

	public void Update(Vector value, bool valid, double dt, double confirmSec)
	{
		double num = value.Size();
		if (!valid || num <= 0.0 || dt <= 0.0)
		{
			Reset();
			return;
		}
		TmpVector.DeepCopy(value);
		TmpVector.MultiplyEqual(1.0 / num);
		if (Samples > 0 && Direction.DotProduct(TmpVector) < 0.866)
		{
			ClearWindow();
		}
		if (Samples == 0)
		{
			Direction.DeepCopy(TmpVector);
		}
		double num2 = Math.Min(dt, 0.05);
		Vector sum = Sum;
		sum.X += value.X * num2;
		Vector sum2 = Sum;
		sum2.Y += value.Y * num2;
		Vector sum3 = Sum;
		sum3.Z += value.Z * num2;
		Elapsed += num2;
		Samples++;
		if ((double)Samples >= 3.0 && Elapsed >= Math.Max(confirmSec, 0.02))
		{
			Sum.Multiply(1.0 / Elapsed, Value);
			ClearWindow();
		}
	}
}

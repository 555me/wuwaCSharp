using System;

public class BezierMoveUnit
{
	public const int SAMPLE_COUNT = 128;

	public const float DURATION_SAFE_RATIO = 1.0005f;

	public const float MIN_DURATION = 0.01f;

	private readonly Vector StartPoint = Vector.Create();

	private readonly Vector EndPoint = Vector.Create();

	private readonly Vector StartSpeed = Vector.Create();

	private readonly Vector EndSpeed = Vector.Create();

	private float MaxSpeed;

	private float Duration;

	private readonly Vector Coef1 = Vector.Create();

	private readonly Vector Coef2 = Vector.Create();

	private readonly Vector Coef3 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDelta = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpEnvelope = Vector.Create();

	public float TimeLength => Duration;

	public void SetAll(Vector startPoint, Vector endPoint, Vector startSpeed, Vector endSpeed, float maxSpeed)
	{
		StartPoint.DeepCopy(startPoint);
		EndPoint.DeepCopy(endPoint);
		StartSpeed.DeepCopy(startSpeed);
		EndSpeed.DeepCopy(endSpeed);
		MaxSpeed = maxSpeed;
		ClampSpeed(StartSpeed);
		ClampSpeed(EndSpeed);
	}

	public void SetStartPoint(Vector startPoint)
	{
		StartPoint.DeepCopy(startPoint);
	}

	public void Init()
	{
		EndPoint.Subtraction(StartPoint, TmpDelta);
		Duration = CalcDuration(TmpDelta);
		double num = Duration;
		Coef1.X = StartSpeed.X * num;
		Coef1.Y = StartSpeed.Y * num;
		Coef1.Z = StartSpeed.Z * num;
		Coef2.X = 3.0 * TmpDelta.X - (2.0 * StartSpeed.X + EndSpeed.X) * num;
		Coef2.Y = 3.0 * TmpDelta.Y - (2.0 * StartSpeed.Y + EndSpeed.Y) * num;
		Coef2.Z = 3.0 * TmpDelta.Z - (2.0 * StartSpeed.Z + EndSpeed.Z) * num;
		Coef3.X = -2.0 * TmpDelta.X + (StartSpeed.X + EndSpeed.X) * num;
		Coef3.Y = -2.0 * TmpDelta.Y + (StartSpeed.Y + EndSpeed.Y) * num;
		Coef3.Z = -2.0 * TmpDelta.Z + (StartSpeed.Z + EndSpeed.Z) * num;
	}

	public void GetLocation(float time, Vector output)
	{
		double alpha = GetAlpha(time);
		output.X = StartPoint.X + alpha * (Coef1.X + alpha * (Coef2.X + alpha * Coef3.X));
		output.Y = StartPoint.Y + alpha * (Coef1.Y + alpha * (Coef2.Y + alpha * Coef3.Y));
		output.Z = StartPoint.Z + alpha * (Coef1.Z + alpha * (Coef2.Z + alpha * Coef3.Z));
	}

	public void GetSpeed(float time, Vector output)
	{
		if ((double)Duration < 1E-08)
		{
			output.DeepCopy(EndSpeed);
			return;
		}
		double alpha = GetAlpha(time);
		double num = 1.0 / (double)Duration;
		output.X = (Coef1.X + alpha * (2.0 * Coef2.X + 3.0 * alpha * Coef3.X)) * num;
		output.Y = (Coef1.Y + alpha * (2.0 * Coef2.Y + 3.0 * alpha * Coef3.Y)) * num;
		output.Z = (Coef1.Z + alpha * (2.0 * Coef2.Z + 3.0 * alpha * Coef3.Z)) * num;
	}

	public override string ToString()
	{
		return $"Duration: {Duration}, Points: {((object)StartPoint).ToString()} -> {((object)EndPoint).ToString()}\n  MaxSpeed: {MaxSpeed}, Speeds: {((object)StartSpeed).ToString()} -> {((object)EndSpeed).ToString()}";
	}

	private double GetAlpha(float time)
	{
		if ((double)Duration < 1E-08)
		{
			return 0.0;
		}
		double num = time / Duration;
		if (num < 0.0)
		{
			return 0.0;
		}
		if (!(num > 1.0))
		{
			return num;
		}
		return 1.0;
	}

	private void ClampSpeed(Vector speed)
	{
		double num = speed.Size();
		if (!(num <= (double)MaxSpeed) && !(num < 1E-08))
		{
			speed.MultiplyEqual((double)MaxSpeed / num);
		}
	}

	private float CalcDuration(Vector delta)
	{
		if ((double)MaxSpeed < 0.0001)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "BezierMoveUnit MaxSpeed 非法", new ReadOnlySpan<(string, object)>(("MaxSpeed", (object)MaxSpeed)));
			return 0.01f;
		}
		double num = delta.SizeSquared();
		if (num < 0.0001)
		{
			return 0.01f;
		}
		double num2 = (double)MaxSpeed * (double)MaxSpeed;
		double num3 = 0.0;
		for (int i = 1; i < 128; i++)
		{
			double num4 = (double)i / 128.0;
			double num5 = 6.0 * num4 * (1.0 - num4);
			double num6 = 3.0 * num4 * num4 - 4.0 * num4 + 1.0;
			double num7 = 3.0 * num4 * num4 - 2.0 * num4;
			TmpEnvelope.X = num6 * StartSpeed.X + num7 * EndSpeed.X;
			TmpEnvelope.Y = num6 * StartSpeed.Y + num7 * EndSpeed.Y;
			TmpEnvelope.Z = num6 * StartSpeed.Z + num7 * EndSpeed.Z;
			double num8 = TmpEnvelope.DotProduct(delta);
			double num9 = num2 - TmpEnvelope.SizeSquared();
			if (num9 < 0.0)
			{
				num9 = 0.0;
			}
			double num10 = Math.Sqrt(num8 * num8 + num * num9);
			double num11;
			if (num8 > 0.0 && num9 > 1E-08)
			{
				num11 = num5 * (num10 + num8) / num9;
			}
			else
			{
				double num12 = num10 - num8;
				if (num12 < 1E-08)
				{
					continue;
				}
				num11 = num5 * num / num12;
			}
			if (num11 > num3)
			{
				num3 = num11;
			}
		}
		num3 *= 1.000499963760376;
		if (!(num3 > 0.009999999776482582))
		{
			return 0.01f;
		}
		return (float)num3;
	}
}

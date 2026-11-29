using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsQteSimulator
{
	private const double TWO_PI = Math.PI * 2.0;

	public static DartsQteState CreateInitialState()
	{
		return new DartsQteState
		{
			NormalizedPosition = 0f,
			Direction = EDartsQteDirection.Forward,
			ElapsedSeconds = 0f
		};
	}

	private static void TickMutable(float deltaSeconds, DartsQteState state, float cycleDurationSeconds, float speedScale)
	{
		if (cycleDurationSeconds <= 0f || speedScale <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cycleDurationSeconds", cycleDurationSeconds);
			buffer[1] = ("speedScale", speedScale);
			instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsQteSimulator] Invalid QTE speed config", (ReadOnlySpan<(string, object)>)buffer);
		}
		double num = 2.0 / (double)cycleDurationSeconds * (double)speedScale;
		double num2 = (double)state.NormalizedPosition + (double)state.Direction * num * (double)deltaSeconds;
		EDartsQteDirection direction = state.Direction;
		while (num2 < 0.0 || num2 > 1.0)
		{
			if (num2 > 1.0)
			{
				num2 = 2.0 - num2;
				direction = EDartsQteDirection.Backward;
			}
			if (num2 < 0.0)
			{
				num2 = 0.0 - num2;
				direction = EDartsQteDirection.Forward;
			}
		}
		state.NormalizedPosition = (float)num2;
		state.Direction = direction;
		state.ElapsedSeconds = (float)((double)state.ElapsedSeconds + (double)deltaSeconds);
	}

	public static void TickInPlace(float deltaSeconds, DartsQteState state, float cycleDurationSeconds, float speedScale = 1f)
	{
		TickMutable(deltaSeconds, state, cycleDurationSeconds, speedScale);
	}

	public static EDartsThrowGrade SampleGrade(float position, float perfectWindowRatio, float goodWindowRatio)
	{
		double num = Math.Abs((double)position - 0.5) * 2.0;
		if (num <= (double)perfectWindowRatio)
		{
			return EDartsThrowGrade.Perfect;
		}
		if (num <= (double)goodWindowRatio)
		{
			return EDartsThrowGrade.Good;
		}
		return EDartsThrowGrade.Bad;
	}

	public static DartsBoardLocal ResolveFinalLocal(DartsBoardLocal aimLocal, EDartsThrowGrade grade, in DartsResolvedDartConfig dart, IDartsRandomSource random)
	{
		float scatterRadius = GetScatterRadius(grade, in dart);
		double num = Math.Sqrt(random.NextUnitFloat()) * (double)scatterRadius;
		double num2 = (double)random.NextUnitFloat() * (Math.PI * 2.0);
		double num3 = (double)aimLocal.Xmm + Math.Cos(num2) * num;
		double num4 = (double)aimLocal.Ymm + Math.Sin(num2) * num;
		return new DartsBoardLocal
		{
			Xmm = (float)num3,
			Ymm = (float)num4
		};
	}

	private static float GetScatterRadius(EDartsThrowGrade grade, in DartsResolvedDartConfig dart)
	{
		return grade switch
		{
			EDartsThrowGrade.Perfect => dart.ScatterRadiusPerfectMm, 
			EDartsThrowGrade.Good => dart.ScatterRadiusGoodMm, 
			EDartsThrowGrade.Bad => dart.ScatterRadiusBadMm, 
			_ => 0f, 
		};
	}
}

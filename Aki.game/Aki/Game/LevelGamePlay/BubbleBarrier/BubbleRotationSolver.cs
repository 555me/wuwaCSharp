using System;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public class BubbleRotationSolver
{
	private const float LONG_TICK_WARNING_THRESHOLD_MS = 50f;

	private float _angleDeg;

	private float _durationMs = 1000f;

	private float _elapsedMs;

	private bool _rotatingInternal;

	private bool _hasWarnedLongTick;

	private UCurveFloat? _rotateCurve;

	public double PivotX { get; private set; }

	public double PivotY { get; private set; }

	public double PivotZ { get; private set; }

	public double AxisX { get; private set; }

	public double AxisY { get; private set; }

	public double AxisZ { get; private set; } = 1.0;

	public bool IsFinished => !_rotatingInternal;

	public bool Start(double pivotX, double pivotY, double pivotZ, double hitX, double hitY, double hitZ, double dirX, double dirY, double dirZ, float angleDeg, float durationMs, UCurveFloat? rotateCurve)
	{
		double num = hitX - pivotX;
		double num2 = hitY - pivotY;
		double num3 = hitZ - pivotZ;
		double num4 = num2 * dirZ - num3 * dirY;
		double num5 = num3 * dirX - num * dirZ;
		double num6 = num * dirY - num2 * dirX;
		float num7 = (float)Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
		if (num7 < 0.0001f)
		{
			if (angleDeg != 0f)
			{
				return false;
			}
			num4 = (num5 = 0.0);
			num6 = 1.0;
			num7 = 1f;
		}
		float num8 = 1f / num7;
		num4 *= (double)num8;
		num5 *= (double)num8;
		num6 *= (double)num8;
		PivotX = pivotX;
		PivotY = pivotY;
		PivotZ = pivotZ;
		AxisX = num4;
		AxisY = num5;
		AxisZ = num6;
		_angleDeg = angleDeg;
		_durationMs = Math.Max(durationMs, 0f);
		_elapsedMs = 0f;
		_hasWarnedLongTick = false;
		_rotateCurve = rotateCurve;
		_rotatingInternal = true;
		return true;
	}

	public float Tick(float deltaMs)
	{
		if (_durationMs == 0f)
		{
			_rotatingInternal = false;
			return _angleDeg;
		}
		_elapsedMs += deltaMs;
		float num = _elapsedMs / _durationMs;
		if (num >= 1f)
		{
			num = 1f;
			_rotatingInternal = false;
		}
		UCurveFloat? rotateCurve = _rotateCurve;
		float num2 = ((rotateCurve != null && ((UnrealObject)rotateCurve).IsValid()) ? _rotateCurve.GetFloatValue(num) : (num * num * (3f - 2f * num)));
		return _angleDeg * num2;
	}
}

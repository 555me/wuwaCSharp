using System;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public readonly record struct HookSectorAngleRange(float Begin, float End)
{
	private const float FULL_CIRCLE = 360f;

	private const float WRAP_TOLERANCE = 0.001f;

	public bool Contains(float angle)
	{
		float num = End - Begin;
		if (Math.Abs(num) >= 359.999f)
		{
			return true;
		}
		float num2 = WrapToFullCircle(num);
		if (num2 <= 0.001f)
		{
			return false;
		}
		return WrapToFullCircle(angle - Begin) <= num2 + 0.001f;
	}

	private static float WrapToFullCircle(float angle)
	{
		return (angle % 360f + 360f) % 360f;
	}
}

namespace Sharphereal.Core;

public class Time
{
	public static int frameCount { get; private set; }

	public static float deltaTime { get; private set; }

	public static float unscaledDeltaTime { get; private set; }

	public static void Tick(float deltaTime, float unscaledDeltaTime)
	{
		frameCount++;
		Time.deltaTime = deltaTime;
		Time.unscaledDeltaTime = unscaledDeltaTime;
	}
}

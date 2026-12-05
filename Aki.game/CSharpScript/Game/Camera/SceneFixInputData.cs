namespace CSharpScript.Game.Camera;

public class SceneFixInputData
{
	public float PitchLimitMin;

	public float PitchLimitMax;

	public float YawLimitMin;

	public float YawLimitMax;

	public float PitchInputSpeed;

	public float YawInputSpeed;

	public SceneFixInputData Set(float pitchLimitMin, float pitchLimitMax, float yawLimitMin, float yawLimitMax, float pitchInputSpeed, float yawInputSpeed)
	{
		PitchLimitMin = pitchLimitMin;
		PitchLimitMax = pitchLimitMax;
		YawLimitMin = yawLimitMin;
		YawLimitMax = yawLimitMax;
		PitchInputSpeed = pitchInputSpeed;
		YawInputSpeed = yawInputSpeed;
		return this;
	}

	public void DeepCopy(SceneFixInputData source)
	{
		PitchLimitMin = source.PitchLimitMin;
		PitchLimitMax = source.PitchLimitMax;
		YawLimitMin = source.YawLimitMin;
		YawLimitMax = source.YawLimitMax;
		PitchInputSpeed = source.PitchInputSpeed;
		YawInputSpeed = source.YawInputSpeed;
	}

	public void Reset()
	{
		PitchLimitMin = 0f;
		PitchLimitMax = 0f;
		YawLimitMin = 0f;
		YawLimitMax = 0f;
		PitchInputSpeed = 0f;
		YawInputSpeed = 0f;
	}
}

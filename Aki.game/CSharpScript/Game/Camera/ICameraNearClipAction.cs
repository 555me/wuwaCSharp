namespace CSharpScript.Game.Camera;

public interface ICameraNearClipAction<out T> where T : CameraBaseNearClipConfig
{
	T NearClipConfig { get; }

	void Start();

	bool IsPause();

	void Pause();

	void Resume();

	void End();
}

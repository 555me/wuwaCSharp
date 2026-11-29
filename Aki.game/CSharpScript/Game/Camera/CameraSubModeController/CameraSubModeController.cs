namespace CSharpScript.Game.Camera.CameraSubModeController;

public class CameraSubModeController
{
	public void Start(CameraModelInstance cameraModelInstance)
	{
		OnStart(cameraModelInstance);
	}

	public void Tick(float deltaTime)
	{
		OnTick(deltaTime);
	}

	public void AfterTick(float deltaTime)
	{
		OnAfterTick(deltaTime);
	}

	public void End()
	{
		OnEnd();
	}

	protected virtual void OnStart(CameraModelInstance cameraModelInstance)
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnAfterTick(float deltaTime)
	{
	}

	protected virtual void OnEnd()
	{
	}
}

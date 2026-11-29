namespace CSharpScript.Game.Module.UiCamera;

public abstract class UiCameraComponent
{
	protected UiCamera Owner { get; private set; }

	protected UiCameraModeBase Mode { get; private set; }

	internal void Initialize(UiCamera owner, UiCameraModeBase mode)
	{
		Owner = owner;
		Mode = mode;
		OnInitialize();
	}

	internal void EnterMode()
	{
		OnEnterMode();
	}

	internal void ExitMode()
	{
		OnExitMode();
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnEnterMode()
	{
	}

	protected virtual void OnExitMode()
	{
	}

	public virtual void Apply(UiCameraHandleData data)
	{
	}

	public virtual void Tick(float deltaTime)
	{
	}

	public virtual void Clear()
	{
	}
}

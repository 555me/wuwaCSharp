namespace CSharpScript.Game.World.RemoveWait;

public enum EEntityRemoveWaitCancelReason
{
	Unregistered,
	Timeout,
	EntityDestroyed,
	WorldCleared,
	ActivationError,
	TickError,
	WaitSetupFailed
}

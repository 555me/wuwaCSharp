namespace Aki.Game.LevelGamePlay.SceneInteractHook;

internal readonly record struct HookConfigAdaptResult(EHookConfigAdaptStatus Status, HookInteractionDefinition? Definition, string? Error)
{
	public static HookConfigAdaptResult NotOwned()
	{
		return new HookConfigAdaptResult(EHookConfigAdaptStatus.NotOwnedByNewArchitecture, null, null);
	}

	public static HookConfigAdaptResult Success(HookInteractionDefinition definition)
	{
		return new HookConfigAdaptResult(EHookConfigAdaptStatus.Success, definition, null);
	}

	public static HookConfigAdaptResult Invalid(string error)
	{
		return new HookConfigAdaptResult(EHookConfigAdaptStatus.Invalid, null, error);
	}
}

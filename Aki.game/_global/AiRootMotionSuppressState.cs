using UnrealEngine;

public struct AiRootMotionSuppressState
{
	public bool Active;

	public ERootMotionMode MainMode;

	public bool HasShellOverride;

	public ERootMotionMode ShellMode;
}

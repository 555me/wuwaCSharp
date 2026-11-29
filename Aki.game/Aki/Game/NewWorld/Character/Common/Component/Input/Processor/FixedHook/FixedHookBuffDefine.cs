namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public static class FixedHookBuffDefine
{
	public const long DefaultMechaHookBuffId = 7101002002L;

	public static long GetMechaHookBuffId(FixedHookTargetSnapshot snapshot)
	{
		return snapshot.HookEffectBuffId ?? 7101002002L;
	}
}

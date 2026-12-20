using System;
using System.Threading;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public class SceneInteractHookSessionTokenAllocator : IStaticVariableResetter
{
	private static long NextToken;

	static SceneInteractHookSessionTokenAllocator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		NextToken = 0L;
	}

	public static void ResetStaticDefaultValue()
	{
		NextToken = 0L;
	}

	public static long Allocate()
	{
		return Interlocked.Increment(ref NextToken);
	}
}

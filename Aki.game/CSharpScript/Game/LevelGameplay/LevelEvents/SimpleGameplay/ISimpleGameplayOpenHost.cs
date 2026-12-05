using System;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public interface ISimpleGameplayOpenHost
{
	GeneralContext Context { get; }

	Action<string?> SetFinishSendSelfEvent { get; }

	Action<string?> SetFailSendSelfEvent { get; }

	Action<long> SetCreatureDataId { get; }

	Action FinishCallback { get; }

	Action<bool> FinishWithResultCallback { get; }
}

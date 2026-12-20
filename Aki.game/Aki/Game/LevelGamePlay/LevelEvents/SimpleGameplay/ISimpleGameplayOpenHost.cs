using System;
using CSharpScript.Game.LevelGamePlay;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public interface ISimpleGameplayOpenHost
{
	GeneralContext Context { get; }

	int? ContextEntityId { get; }

	Entity? ContextEntity { get; }

	Action<string?> SetFinishSendSelfEvent { get; }

	Action<string?> SetFailSendSelfEvent { get; }

	Action<long> SetCreatureDataId { get; }

	Action FinishCallback { get; }

	Action<bool> FinishWithResultCallback { get; }
}

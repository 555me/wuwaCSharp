using System;

namespace CSharpScript.Game.World.StepSequence;

public interface ISequenceAbortSignal
{
	bool Aborted { get; }

	Nullable Promise { get; }

	void Abort();
}

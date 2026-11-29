using System;
using CSharpScript.Game.World.StepSequence;

namespace CSharpScript.Game.Module.DataLayerSwitch;

internal class DataLayerTransitionAbortSignal : ISequenceAbortSignal
{
	private readonly CustomPromise<bool> AbortPromise = new CustomPromise<bool>();

	public bool Aborted => AbortPromise.IsFulfilled;

	public Nullable Promise
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return AbortPromise.Promise;
		}
	}

	public void Abort()
	{
		AbortPromise.SetResult(true);
	}
}

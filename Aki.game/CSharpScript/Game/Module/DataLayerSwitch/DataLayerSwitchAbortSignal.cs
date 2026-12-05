using System;
using CSharpScript.Game.World.StepSequence;

namespace CSharpScript.Game.Module.DataLayerSwitch;

public class DataLayerSwitchAbortSignal : ISequenceAbortSignal
{
	public bool Aborted => GameModeModel.Instance?.SwitchDataLayerContext.DataLayerSwitchAborted ?? false;

	public Nullable Promise
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			return GameModeModel.Instance?.SwitchDataLayerContext.DataLayerSwitchAbortPromise?.Promise;
		}
	}

	public void Abort()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchAbortSignal:Abort", default(ReadOnlySpan<(string, object)>));
		GameModeModel.Instance?.SwitchDataLayerContext.AbortDataLayerSwitch();
	}
}

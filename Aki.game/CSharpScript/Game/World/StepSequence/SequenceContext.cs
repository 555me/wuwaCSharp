using System;

namespace CSharpScript.Game.World.StepSequence;

public class SequenceContext
{
	private bool StopRequested;

	private readonly ISequenceAbortSignal AbortSignal;

	public bool IsStopRequested => StopRequested;

	public SequenceContext(ISequenceAbortSignal abortSignal)
	{
		AbortSignal = abortSignal;
	}

	public void Stop()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "StepSequence:请求提前结束(Stop)", default(ReadOnlySpan<(string, object)>));
		StopRequested = true;
	}

	public void Abort()
	{
		AbortSignal.Abort();
	}
}

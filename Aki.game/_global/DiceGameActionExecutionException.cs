using System;

internal sealed class DiceGameActionExecutionException : InvalidOperationException
{
	internal DiceGameActionAbortReason Reason { get; }

	internal DiceGameActionExecutionException(DiceGameActionAbortReason reason, string message, Exception? innerException = null)
		: base(message, innerException)
	{
		Reason = reason;
	}
}

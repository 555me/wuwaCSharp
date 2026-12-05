using System;

namespace CSharpScript.Game.Utils.Command;

public class Receiver<T> : IReceiver<T> where T : ICommandType
{
	public required Action<TCommandHandleParams<T>> ReceiveExecute { get; init; }

	public Action<TCommandHandleParams<T>>? ReceiveUndo { get; init; }
}

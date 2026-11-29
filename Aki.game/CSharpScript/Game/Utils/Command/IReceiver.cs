using System;

namespace CSharpScript.Game.Utils.Command;

public interface IReceiver<T> where T : ICommandType
{
	Action<TCommandHandleParams<T>> ReceiveExecute { get; init; }

	Action<TCommandHandleParams<T>>? ReceiveUndo { get; init; }
}

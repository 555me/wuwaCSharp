using System;

namespace CSharpScript.Game.Utils.Command;

public interface IGameCommand<T> : IGameCommandBase where T : ICommandType
{
	Action<TCommandHandleParams<T>>? Execute { get; set; }

	Action<TCommandHandleParams<T>>? Undo { get; set; }

	TCommandHandleParams<T>? Params { get; set; }
}

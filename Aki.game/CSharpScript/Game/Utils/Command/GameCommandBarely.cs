using System;

namespace CSharpScript.Game.Utils.Command;

internal class GameCommandBarely<T> : GameCommandWithValidators<T> where T : ICommandType
{
	public GameCommandBarely(Action<TCommandHandleParams<T>>? execute, Action<TCommandHandleParams<T>>? undo, TCommandHandleParams<T> @params)
	{
		Execute = execute;
		Undo = undo;
		Params = @params;
	}
}

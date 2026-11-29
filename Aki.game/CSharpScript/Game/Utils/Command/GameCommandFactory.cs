using System;

namespace CSharpScript.Game.Utils.Command;

public static class GameCommandFactory
{
	public static IGameCommandWithReceivers<T> CreateGameCommandWithReceivers<T>(TCommandHandleParams<T> @params) where T : ICommandType
	{
		return new GameCommandWithReceivers<T>(@params);
	}

	public static IGameCommand<T> CreateGameCommandBarely<T>(Action<TCommandHandleParams<T>>? execute, Action<TCommandHandleParams<T>>? undo, TCommandHandleParams<T> @params) where T : ICommandType
	{
		return new GameCommandBarely<T>(execute, undo, @params);
	}
}

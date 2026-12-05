using System.Collections.Generic;

namespace CSharpScript.Game.Utils.Command;

internal class GameCommandWithReceivers<T> : GameCommandWithValidators<T>, IGameCommandWithReceivers<T>, IGameCommand<T>, IGameCommandBase where T : ICommandType
{
	public HashSet<IReceiver<T>> Receivers { get; set; } = new HashSet<IReceiver<T>>();

	public GameCommandWithReceivers(TCommandHandleParams<T> @params)
	{
		Params = @params;
	}

	public void AddReceiver(IReceiver<T> receiver)
	{
		Receivers.Add(receiver);
	}

	public void RemoveReceiver(IReceiver<T> receiver)
	{
		Receivers.Remove(receiver);
	}
}

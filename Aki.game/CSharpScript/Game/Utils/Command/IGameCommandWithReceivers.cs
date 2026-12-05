using System.Collections.Generic;

namespace CSharpScript.Game.Utils.Command;

public interface IGameCommandWithReceivers<T> : IGameCommand<T>, IGameCommandBase where T : ICommandType
{
	HashSet<IReceiver<T>> Receivers { get; set; }

	void AddReceiver(IReceiver<T> receiver);

	void RemoveReceiver(IReceiver<T> receiver);
}

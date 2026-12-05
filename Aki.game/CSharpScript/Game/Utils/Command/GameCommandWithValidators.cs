using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Utils.Command;

internal class GameCommandWithValidators<T> : IGameCommand<T>, IGameCommandBase where T : ICommandType
{
	public HashSet<IValidator> Validators = new HashSet<IValidator>();

	public Action<TCommandHandleParams<T>>? Execute { get; set; }

	public Action<TCommandHandleParams<T>>? Undo { get; set; }

	public TCommandHandleParams<T>? Params { get; set; }

	public void AddValidator(IValidator validator)
	{
		Validators.Add(validator);
	}

	public void RemoveValidator(IValidator validator)
	{
		Validators.Remove(validator);
	}
}

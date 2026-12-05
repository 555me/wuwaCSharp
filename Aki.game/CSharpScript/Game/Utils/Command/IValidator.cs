using System;

namespace CSharpScript.Game.Utils.Command;

public interface IValidator
{
	Func<bool> Validate { get; }
}

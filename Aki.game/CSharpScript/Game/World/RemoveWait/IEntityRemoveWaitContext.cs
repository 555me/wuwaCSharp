using Aki.Protocol;

namespace CSharpScript.Game.World.RemoveWait;

public interface IEntityRemoveWaitContext
{
	EntityHandle EntityHandle { get; }

	ERemoveEntityType RemoveType { get; }

	string Source { get; }
}

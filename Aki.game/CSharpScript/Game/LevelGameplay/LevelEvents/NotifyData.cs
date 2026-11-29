using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class NotifyData
{
	public List<AiController>? Entities;

	public BaseActorComponent? Target;
}

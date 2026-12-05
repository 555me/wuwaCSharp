using System;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

public class ActionGroupQueue
{
	public Queue<GameplayActionGroup> Queue = new Queue<GameplayActionGroup>(4);

	public Action? OnFinish;
}

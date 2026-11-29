using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi;

public class SubNodesInfo
{
	public List<LevelAiDecorator> SubDecorators = new List<LevelAiDecorator>();

	public int LastFrameSubNodesTicked = -1;

	public bool SubNodesExecuting;
}

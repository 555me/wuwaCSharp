using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.BehaviorTree;

public class IBTNodeParseEntry
{
	public string classPath;

	public EBTNodeType nodeType;

	public Func<object, IParserContext, IMontageConfigProvider?, Dictionary<string, object?>?> parse;
}

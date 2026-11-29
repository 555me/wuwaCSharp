using System;

namespace CSharpScript.Game.LevelGamePlay;

public class CodeCondition<T> where T : struct, Enum
{
	public Nullable Type;

	public T? CodeType;
}

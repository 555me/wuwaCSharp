using System;

namespace CSharpScript.Game.Ui;

public interface IPrepareLoadStruct
{
	string ResourceId { get; }

	Func<int> CacheCount { get; }
}

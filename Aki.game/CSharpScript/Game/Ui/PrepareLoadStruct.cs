using System;

namespace CSharpScript.Game.Ui;

public class PrepareLoadStruct : IPrepareLoadStruct
{
	public string ResourceId { get; set; } = "";

	public Func<int> CacheCount { get; set; } = () => 0;
}

using System.Collections.Generic;

public class TableTextArgNew(string? textKey, params IReadOnlyList<object?> args)
{
	public IReadOnlyList<object?> Params = args;

	public string? TextKey = textKey;
}

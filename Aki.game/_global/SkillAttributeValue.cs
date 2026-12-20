using System;
using System.Collections.Generic;

public readonly struct SkillAttributeValue(string textKey, IReadOnlyList<string>? args = null)
{
	public readonly string TextKey = textKey;

	public readonly IReadOnlyList<string> Args = args ?? Array.Empty<string>();
}

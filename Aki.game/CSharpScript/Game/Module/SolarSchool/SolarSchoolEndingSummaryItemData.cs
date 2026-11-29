using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolEndingSummaryItemData(string titleTextId, string contentTextId, IReadOnlyList<string> contentParams)
{
	public readonly string TitleTextId = titleTextId;

	public readonly string ContentTextId = contentTextId;

	public readonly IReadOnlyList<string> ContentParams = contentParams;
}

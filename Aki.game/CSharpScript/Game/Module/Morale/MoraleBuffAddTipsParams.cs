using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffAddTipsParams
{
	public UUIItem? ItemForLocation;

	public string? TitleKey;

	public List<IMoraleBuffAddItemData>? DataList;
}

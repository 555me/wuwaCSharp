using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public class MapMarkToggleItemData : IMapMarkToggleItemData
{
	public string NameId { get; set; } = "";

	public Func<EToggleState>? GetToggleResultCallback { get; set; }

	public Func<EToggleState, bool>? SetToggleStateCallback { get; set; }

	public bool? ShowInRecallInstance { get; set; }
}

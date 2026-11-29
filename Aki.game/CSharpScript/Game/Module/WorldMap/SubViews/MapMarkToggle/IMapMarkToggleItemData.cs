using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public interface IMapMarkToggleItemData
{
	string NameId { get; set; }

	Func<EToggleState> GetToggleResultCallback { get; set; }

	Func<EToggleState, bool> SetToggleStateCallback { get; set; }

	bool? ShowInRecallInstance { get; set; }
}

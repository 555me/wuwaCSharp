using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

[Flags]
public enum EItemVisualState
{
	None = 0,
	Selected = 1,
	Floating = 2,
	InLayerMode = 4,
	DragOther = 8,
	Dragging = 0x10,
	Hovered = 0x20
}

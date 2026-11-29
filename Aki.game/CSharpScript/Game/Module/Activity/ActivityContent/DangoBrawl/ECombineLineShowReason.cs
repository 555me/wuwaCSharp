using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

[Flags]
public enum ECombineLineShowReason
{
	None = 0,
	Hover = 1,
	Drag = 2,
	Holding = 4,
	Partner = 8,
	Always = 0x10
}

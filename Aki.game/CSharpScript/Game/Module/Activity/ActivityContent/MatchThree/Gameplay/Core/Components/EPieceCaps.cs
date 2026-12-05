using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

[Flags]
public enum EPieceCaps
{
	None = 0,
	Fallable = 2,
	Swappable = 4,
	AdjacentClear = 0x10,
	Land = 0x20,
	Matchable = 0x80,
	SwapEffect = 0x100,
	Block = 0x400,
	Chain = 0x800,
	Clearable = 0x1000,
	Health = 0x2000
}

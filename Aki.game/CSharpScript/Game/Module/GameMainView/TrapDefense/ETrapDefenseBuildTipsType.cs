using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

[Flags]
public enum ETrapDefenseBuildTipsType
{
	None = 0,
	Build = 1,
	Rotate = 2,
	Recycle = 4,
	Pollute = 8,
	Disable = 0x10
}

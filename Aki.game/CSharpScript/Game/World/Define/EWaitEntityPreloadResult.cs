using System;

namespace CSharpScript.Game.World.Define;

[Flags]
public enum EWaitEntityPreloadResult
{
	None = 0,
	Fail = 1,
	Timeout = 2,
	Cancel = 4,
	Finished = 8
}

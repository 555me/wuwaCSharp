using System;

namespace CSharpScript.Game.Module.UiCamera;

[Flags]
public enum EUiCameraInputBlockReason
{
	None = 0,
	Blend = 1,
	Sequence = 2,
	Loading = 4
}

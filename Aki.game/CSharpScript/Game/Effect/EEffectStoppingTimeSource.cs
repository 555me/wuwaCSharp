using System;

namespace CSharpScript.Game.Effect;

[Flags]
public enum EEffectStoppingTimeSource
{
	ScenePaused = 1,
	TakePhotoPaused = 2
}

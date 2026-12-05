using System;

namespace CSharpScript.Game.Module.Plot.Flow;

[Flags]
public enum ESeamlessFinalizeFlag
{
	None = 0,
	ActorAllStop = 1,
	ExitMovieMode = 2,
	ExitSequenceCamera = 4,
	UiRemoveAspectView = 8,
	TemplateResetCamera = 0x10
}

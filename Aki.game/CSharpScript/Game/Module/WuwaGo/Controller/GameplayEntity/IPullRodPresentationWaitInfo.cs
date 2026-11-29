using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public interface IPullRodPresentationWaitInfo
{
	SceneInteractionActor SceneActor { get; }

	ULevelSequence Sequence { get; }

	float PlayRate { get; }
}

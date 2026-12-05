using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class PullRodPresentationWaitInfo : IPullRodPresentationWaitInfo
{
	public required SceneInteractionActor SceneActor { get; init; }

	public required ULevelSequence Sequence { get; init; }

	public required float PlayRate { get; init; }
}

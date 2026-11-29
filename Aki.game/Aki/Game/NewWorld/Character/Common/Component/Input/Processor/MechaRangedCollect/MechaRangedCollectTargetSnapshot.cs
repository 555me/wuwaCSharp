using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

public readonly record struct MechaRangedCollectTargetSnapshot(FVectorDouble HookLocation, int OwnerEntityId, int EntityId, bool CollectingWithProgress, bool PresentationFinished, long BuffId, long SessionToken, bool CollectExecuted, float ReturnInitialSpeed, int SkillId = 0);

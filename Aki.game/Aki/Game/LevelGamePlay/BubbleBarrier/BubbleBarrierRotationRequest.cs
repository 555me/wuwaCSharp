using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

internal readonly record struct BubbleBarrierRotationRequest(FVector Origin, FVector Direction, float HitT);

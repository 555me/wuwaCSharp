using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

internal readonly record struct BubbleEliminationRequest(int RenderHandle, FVectorDouble Position, BPE_BubbleColor Color, BubbleBarrierDefine.EBubbleEliminateReason Reason);

using AkiClient.Game.Aki.GamePlay.Bubble.Enum;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

internal readonly record struct BubbleGhostRequest(double X, double Y, double Z, BPE_BubbleColor Color);

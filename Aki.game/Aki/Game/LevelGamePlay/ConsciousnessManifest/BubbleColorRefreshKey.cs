using AkiClient.Game.Aki.GamePlay.Bubble.Enum;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

internal readonly record struct BubbleColorRefreshKey(int SessionId, EConsciousnessManifestMode Mode, int RevealVersion, int BarrierStateVersion, int TagVersion, int PendingShotCount, bool ReloadRequested, BPE_BubbleColor? ForcedColor, bool HasLoadedUniversal, BPE_BubbleColor Color, BPE_BubbleColor? UniversalColor, BPE_BubbleColor? BlockColor, bool UniversalActive, int ConsecutiveSuccessCount, int ContributionCount, int UsableColorCount);

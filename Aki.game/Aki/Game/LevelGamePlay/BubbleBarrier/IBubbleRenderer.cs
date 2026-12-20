using AkiClient.Game.Aki.GamePlay.Bubble;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public interface IBubbleRenderer
{
	bool Initialize(AActor barrierActor, USceneComponent rootComp, PDA_BubbleBarrierConfig_C config);

	void Destroy();

	int CreateBubble(double x, double y, double z, BPE_BubbleColor color);

	int CreateCore(double x, double y, double z);

	void ReleaseBubble(int handle);

	void SetBubbleScale(int handle, float scale);
}

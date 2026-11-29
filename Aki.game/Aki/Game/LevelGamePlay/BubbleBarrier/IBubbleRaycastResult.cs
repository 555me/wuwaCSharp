namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public interface IBubbleRaycastResult
{
	bool Hit { get; set; }

	int HitSlot { get; set; }

	float HitT { get; set; }

	int AttachKey { get; set; }

	int AttachX { get; set; }

	int AttachY { get; set; }

	int AttachZ { get; set; }
}

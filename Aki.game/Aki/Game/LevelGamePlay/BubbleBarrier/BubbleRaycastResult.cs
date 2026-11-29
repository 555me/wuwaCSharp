namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public class BubbleRaycastResult : IBubbleRaycastResult, IClear
{
	public required bool Hit { get; set; }

	public required int HitSlot { get; set; }

	public required float HitT { get; set; }

	public required int AttachKey { get; set; }

	public required int AttachX { get; set; }

	public required int AttachY { get; set; }

	public required int AttachZ { get; set; }

	public bool ClearObject()
	{
		Hit = false;
		HitSlot = -1;
		HitT = 0f;
		AttachKey = -1;
		AttachX = 0;
		AttachY = 0;
		AttachZ = 0;
		return true;
	}
}

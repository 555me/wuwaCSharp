using System;

internal class PinballBattleBossComingTipsParam : IPinballBattleBossComingTipsParam, IPinballBattleTipsBaseParam
{
	public int BossTypeId { get; set; }

	public Action? CloseCallback { get; set; }

	public bool? AddMask { get; set; }

	public int? CloseTime { get; set; }

	public bool? MoveToBehind { get; set; }
}

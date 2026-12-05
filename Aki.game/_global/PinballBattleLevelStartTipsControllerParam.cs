using System;

internal class PinballBattleLevelStartTipsControllerParam : IPinballBattleLevelStartTipsParam, IPinballBattleTipsBaseParam
{
	public int CurWave { get; set; }

	public int MaxWave { get; set; }

	public Action? CloseCallback { get; set; }

	public bool? AddMask { get; set; }

	public int? CloseTime { get; set; }

	public bool? MoveToBehind { get; set; }
}

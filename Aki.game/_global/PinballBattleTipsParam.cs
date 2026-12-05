using System;

internal class PinballBattleTipsParam : IPinballBattleTipsBaseParam
{
	public Action? CloseCallback { get; set; }

	public bool? AddMask { get; set; }

	public int? CloseTime { get; set; }

	public bool? MoveToBehind { get; set; }
}

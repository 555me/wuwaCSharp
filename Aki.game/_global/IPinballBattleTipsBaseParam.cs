using System;

public interface IPinballBattleTipsBaseParam
{
	Action? CloseCallback { get; }

	bool? AddMask { get; }

	int? CloseTime { get; }

	bool? MoveToBehind { get; }
}

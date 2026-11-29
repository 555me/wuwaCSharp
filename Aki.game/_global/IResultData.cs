using System.Collections.Generic;

public interface IResultData
{
	EGamePlayResult Result { get; }

	int? Score { get; }

	int? PassTime { get; }

	bool IsNewRecord { get; }

	TItem[]? Reward { get; }

	int AutoCloseTime { get; }

	IReadOnlyList<IButtonPreset> ButtonList { get; }
}

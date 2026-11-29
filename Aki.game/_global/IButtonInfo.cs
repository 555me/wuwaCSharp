using System;

public interface IButtonInfo
{
	Action<int> Function { get; set; }

	string Text { get; set; }

	int Index { get; set; }

	ERedDotName? RedDotName { get; set; }

	int? RedDotId { get; set; }
}

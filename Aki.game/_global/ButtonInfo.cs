using System;

public class ButtonInfo : IButtonInfo
{
	public Action<int> Function { get; set; }

	public string Text { get; set; }

	public int Index { get; set; }

	public ERedDotName? RedDotName { get; set; }

	public int? RedDotId { get; set; }
}

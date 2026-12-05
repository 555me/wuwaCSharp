using System;

public class ButtonPreset : IButtonPreset
{
	public string Title { get; set; }

	public Action ClickFunc { get; set; }
}

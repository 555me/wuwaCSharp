using System;

public interface IButtonPreset
{
	string Title { get; }

	Action ClickFunc { get; }
}

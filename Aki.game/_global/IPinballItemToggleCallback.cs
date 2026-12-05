using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using UnrealEngine;

public interface IPinballItemToggleCallback
{
	PinballItemView View { get; set; }

	EToggleState State { get; set; }

	object? Data { get; set; }
}

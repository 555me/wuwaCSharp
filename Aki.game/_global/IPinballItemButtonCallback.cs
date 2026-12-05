using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public interface IPinballItemButtonCallback
{
	PinballItemView View { get; set; }

	object? Data { get; set; }
}

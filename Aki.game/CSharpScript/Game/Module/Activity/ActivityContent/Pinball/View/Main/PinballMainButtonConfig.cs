using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainButtonConfig : IPinballMainButtonConfig
{
	public EPinballMainButtonFunctionType Type { get; set; }

	public int UiRegisterId { get; set; }

	public int? FunctionId { get; set; }

	public ERedDotName? RedDotName { get; set; }

	public Func<bool>? ShowRedDot { get; set; }

	public Action<UUIText?>? SetTextCallback { get; set; }

	public Action? OnClickCallback { get; set; }

	public Func<bool>? ShowCallback { get; set; }
}

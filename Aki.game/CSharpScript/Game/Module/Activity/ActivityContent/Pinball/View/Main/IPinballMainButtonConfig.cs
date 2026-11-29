using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public interface IPinballMainButtonConfig
{
	EPinballMainButtonFunctionType Type { get; set; }

	int UiRegisterId { get; set; }

	int? FunctionId { get; set; }

	ERedDotName? RedDotName { get; set; }

	Func<bool>? ShowRedDot { get; set; }

	Action<UUIText?>? SetTextCallback { get; set; }

	Action? OnClickCallback { get; set; }

	Func<bool>? ShowCallback { get; set; }
}

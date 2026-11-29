using System;
using CSharpScript.Game.Module.HonamiStory;
using UnrealEngine;

public interface IHonamiStoryMainButtonConfig
{
	EHonamiStoryMainButtonFunctionType Type { get; set; }

	EHonamiStoryMainComponent ComponentId { get; set; }

	EFunctionType? FunctionId { get; set; }

	Func<bool>? ShowRedDot { get; set; }

	Action<UUIText?>? SetTextCallback { get; set; }

	Action? OnClickCallback { get; set; }

	Func<bool>? ShowCallback { get; set; }

	string? SpecialSequenceName { get; set; }

	string? SpecialParamName { get; set; }
}

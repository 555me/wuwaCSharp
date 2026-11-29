using System;
using CSharpScript.Game.Module.HonamiStory;
using UnrealEngine;

public class HonamiStoryMainButtonConfig : IHonamiStoryMainButtonConfig
{
	public EHonamiStoryMainButtonFunctionType Type { get; set; }

	public EHonamiStoryMainComponent ComponentId { get; set; }

	public EFunctionType? FunctionId { get; set; }

	public Func<bool>? ShowRedDot { get; set; }

	public Action<UUIText?>? SetTextCallback { get; set; }

	public Action? OnClickCallback { get; set; }

	public Func<bool>? ShowCallback { get; set; }

	public string? SpecialSequenceName { get; set; }

	public string? SpecialParamName { get; set; }
}

using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.GenericPrompt;

public interface IPromptParamHub
{
	int TypeId { get; set; }

	TableTextArgNew? MainTextObj { get; set; }

	TableTextArgNew? ExtraTextObj { get; set; }

	int? PromptId { get; set; }

	IReadOnlyList<object>? MainTextParams { get; set; }

	IReadOnlyList<object>? ExtraTextParams { get; set; }

	Action? CloseCallback { get; set; }

	float? Duration { get; set; }

	string? PromptKey { get; set; }

	object? ExtraParamObj { get; }
}

using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.GenericPrompt;

public class PromptParamHub<T> : IPromptParamHub
{
	public int TypeId { get; set; }

	public TableTextArgNew? MainTextObj { get; set; }

	public TableTextArgNew? ExtraTextObj { get; set; }

	public int? PromptId { get; set; }

	public IReadOnlyList<object>? MainTextParams { get; set; }

	public IReadOnlyList<object>? ExtraTextParams { get; set; }

	public Action? CloseCallback { get; set; }

	public float? Duration { get; set; }

	public string? PromptKey { get; set; }

	public T? ExtraParam { get; set; }

	public object? ExtraParamObj => ExtraParam;
}

using System;
using System.Collections.Generic;

public class CompositeError : Exception
{
	public readonly List<Exception> Errors = new List<Exception>();

	public CompositeError(List<Exception> errors, string? message = null)
		: base(message ?? $"CompositeError (包含 {errors.Count} 个错误)")
	{
		Errors = errors;
		string text = "";
		for (int i = 0; i < errors.Count; i++)
		{
			Exception ex = errors[i];
			text += $"[错误 {i + 1}] {ex.StackTrace ?? ex.Message}\n\n";
		}
		Data["FullStackTrace"] = StackTrace + " " + text;
	}
}

using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class TeachingTipsViewData : UiViewData
{
	public const int DEFAULT_DURATION_MS = 3000;

	public string TextId = "";

	public object[] TextParams = Array.Empty<object>();

	public int DurationMs = 3000;

	public Action? OnFinished;
}

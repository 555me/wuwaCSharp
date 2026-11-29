using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class ChatPopViewData
{
	public List<string>? FlowId;

	public Action? OnAllShownCallback;

	public int Condition;

	public int? ParentViewId;
}

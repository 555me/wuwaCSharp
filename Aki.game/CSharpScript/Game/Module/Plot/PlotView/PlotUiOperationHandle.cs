using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.PlotView;

public sealed class PlotUiOperationHandle
{
	public string Name { get; }

	public EUiViewName TargetView { get; }

	public PlotUiAsyncOperation Operation { get; }

	public CustomPromise<bool> ResultPromise { get; }

	public Action? OnCancel { get; }

	public PlotUiOperationHandle(string name, EUiViewName targetView, PlotUiAsyncOperation operation, CustomPromise<bool> resultPromise, Action? onCancel = null)
	{
		Name = name;
		TargetView = targetView;
		Operation = operation;
		ResultPromise = resultPromise;
		OnCancel = onCancel;
	}
}

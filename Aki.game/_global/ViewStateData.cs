using System;

internal class ViewStateData
{
	public EBusinessSkipDefine ViewState;

	public Action? ExitFunc;

	public Delegate? EnterFunc;

	public object[] Params = Array.Empty<object>();

	public ViewStateData(EBusinessSkipDefine viewState, Action? exitFunc, Delegate? enterFunc)
	{
		ViewState = viewState;
		ExitFunc = exitFunc;
		EnterFunc = enterFunc;
	}
}

using System;

public class FunctionButtonInfo
{
	public string SpritePath { get; set; }

	public Func<bool> StateFunc { get; set; }

	public Action CallBack { get; set; }

	public FunctionButtonInfo(string spritePath, Func<bool> stateFunc, Action callBack)
	{
		SpritePath = spritePath;
		StateFunc = stateFunc;
		CallBack = callBack;
	}
}

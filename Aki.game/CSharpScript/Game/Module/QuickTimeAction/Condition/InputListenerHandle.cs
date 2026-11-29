using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class InputListenerHandle
{
	public string ActionName;

	public TInputHandle<InputDistributeDefine.EActionType> Callback;

	public InputListenerHandle(string actionName, TInputHandle<InputDistributeDefine.EActionType> callback)
	{
		ActionName = actionName;
		Callback = callback;
	}
}

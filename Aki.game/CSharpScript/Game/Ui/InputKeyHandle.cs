namespace CSharpScript.Game.Ui;

public class InputKeyHandle : InputDistributeHandle<InputDistributeDefine.EActionType>
{
	public InputKeyHandle(string inputDistributeTag, string name)
		: base(inputDistributeTag, name)
	{
	}

	public void BindAction(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		Bind(actionCallback);
	}

	public void UnBindAction(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		UnBind(actionCallback);
	}

	public void InputKey(bool bPress)
	{
		if (bPress)
		{
			Call(InputDistributeDefine.EActionType.Press);
		}
		else
		{
			Call(InputDistributeDefine.EActionType.Release);
		}
	}
}

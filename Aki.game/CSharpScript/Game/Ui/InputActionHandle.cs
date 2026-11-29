namespace CSharpScript.Game.Ui;

public class InputActionHandle : InputDistributeHandle<InputDistributeDefine.EActionType>
{
	private bool IsPress;

	private bool IsPressTriggerAction;

	public InputActionHandle(string inputDistributeTag, string name)
		: base(inputDistributeTag, name)
	{
	}

	public void SetIsPress(bool value)
	{
		IsPress = value;
	}

	public bool GetIsPress()
	{
		return IsPress;
	}

	public void BindAction(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		Bind(actionCallback);
	}

	public void UnBindAction(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		UnBind(actionCallback);
	}

	public void BindActionIgnoreLimit(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		BindIgnoreLimit(actionCallback);
	}

	public void UnBindActionIgnoreLimit(TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		UnBindIgnoreLimit(actionCallback);
	}

	public void InputAction(bool bPress)
	{
		if (bPress)
		{
			Call(InputDistributeDefine.EActionType.Press);
		}
		else
		{
			Call(InputDistributeDefine.EActionType.Release);
		}
		IsPressTriggerAction = bPress;
	}

	public void InputActionIgnoreLimit(bool bPress)
	{
		if (bPress)
		{
			CallIgnoreLimit(InputDistributeDefine.EActionType.Press);
		}
		else
		{
			CallIgnoreLimit(InputDistributeDefine.EActionType.Release);
		}
	}

	public void TryReleaseActionIfLimitInputDistributeTag()
	{
		if (IsPressTriggerAction)
		{
			InputAction(bPress: false);
		}
	}
}

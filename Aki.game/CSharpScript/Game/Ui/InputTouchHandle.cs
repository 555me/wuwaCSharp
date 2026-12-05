namespace CSharpScript.Game.Ui;

public class InputTouchHandle : InputDistributeHandle<InputDistributeDefine.ITouchData>
{
	public InputTouchHandle(string inputDistributeTag, string name)
		: base(inputDistributeTag, name)
	{
	}

	public void BindTouch(TInputHandle<InputDistributeDefine.ITouchData> touchBeginCallback)
	{
		Bind(touchBeginCallback);
	}

	public void UnBindTouch(TInputHandle<InputDistributeDefine.ITouchData> touchBeginCallback)
	{
		UnBind(touchBeginCallback);
	}

	public void InputTouch(InputDistributeDefine.ITouchData touchData)
	{
		Call(touchData);
	}
}

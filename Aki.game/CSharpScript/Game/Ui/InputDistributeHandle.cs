namespace CSharpScript.Game.Ui;

public class InputDistributeHandle<T>
{
	private readonly string InputDistributeTag = "";

	private InputCallback<T>? Callback;

	private InputCallback<T>? IgnoreLimitCallback;

	public InputDistributeHandle(string inputDistributeTag, string name)
	{
		InputDistributeTag = inputDistributeTag;
		Callback = new InputCallback<T>(name);
		IgnoreLimitCallback = new InputCallback<T>(name);
	}

	public void Reset()
	{
		Callback.Clear();
		Callback = null;
		IgnoreLimitCallback.Clear();
		IgnoreLimitCallback = null;
	}

	protected void Bind(TInputHandle<T> callback)
	{
		Callback.Add(callback);
	}

	public void UnBind(TInputHandle<T> callback)
	{
		Callback.Remove(callback);
	}

	protected void Call(T value)
	{
		Callback.Call(value);
	}

	protected void BindIgnoreLimit(TInputHandle<T> callback)
	{
		IgnoreLimitCallback.Add(callback);
	}

	public void UnBindIgnoreLimit(TInputHandle<T> callback)
	{
		IgnoreLimitCallback.Remove(callback);
	}

	protected void CallIgnoreLimit(T value)
	{
		IgnoreLimitCallback.Call(value);
	}

	public bool HasIgnoreLimit()
	{
		return IgnoreLimitCallback.Length() > 0;
	}

	public bool HasCallback()
	{
		if (Callback.Length() <= 0)
		{
			return IgnoreLimitCallback.Length() > 0;
		}
		return true;
	}

	public string GetInputDistributeTag()
	{
		return InputDistributeTag;
	}
}

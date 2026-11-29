namespace CSharpScript.Game.Ui;

public class InputAxisHandle : InputDistributeHandle<float>
{
	private float CacheAxisValue;

	private float CacheAxisValueIgnoreLimit;

	public InputAxisHandle(string inputDistributeTag, string name)
		: base(inputDistributeTag, name)
	{
	}

	public void BindAxis(TInputHandle<float> axisCallback)
	{
		Bind(axisCallback);
	}

	public void UnBindAxis(TInputHandle<float> axisCallback)
	{
		UnBind(axisCallback);
	}

	public void BindAxisIgnoreLimit(TInputHandle<float> axisCallback)
	{
		BindIgnoreLimit(axisCallback);
	}

	public void UnBindAxisIgnoreLimit(TInputHandle<float> axisCallback)
	{
		UnBindIgnoreLimit(axisCallback);
	}

	public void InputAxis(float value)
	{
		InputCacheAxisValue(value);
		Call(value);
	}

	public void InputAxisIgnoreLimit(float value)
	{
		InputCacheAxisValueIgnoreLimit(value);
		CallIgnoreLimit(value);
	}

	public void InputCacheAxisValue(float value)
	{
		CacheAxisValue = value;
	}

	public void InputCacheAxisValueIgnoreLimit(float value)
	{
		CacheAxisValueIgnoreLimit = value;
	}

	public float GetCacheAxisValue()
	{
		return CacheAxisValue;
	}

	public float GetCacheAxisValueIgnoreLimit()
	{
		return CacheAxisValueIgnoreLimit;
	}
}

using System;

namespace CSharpScript.Launcher.BaseConfig;

public class Partial<T>
{
	private readonly T? Value;

	public Partial(T? value)
	{
		Value = value;
	}

	public U? GetValue<U>(Func<T, U> selector)
	{
		if (Value == null)
		{
			return default;
		}
		return selector(Value);
	}
}

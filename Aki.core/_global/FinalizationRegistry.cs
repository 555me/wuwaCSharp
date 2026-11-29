using System;

public class FinalizationRegistry<TValue, TParam> where TValue : class
{
	private readonly WeakMap<TValue, Finalizer<TParam?>> _Registry = new WeakMap<TValue, Finalizer<TParam>>();

	public bool Register(TValue target, TParam? param, string? reason, Action<TParam?, string?>? callback)
	{
		if (_Registry.TryGetValue(target, out Finalizer<TParam> value))
		{
			value.Dispose();
		}
		Finalizer<TParam> value2 = new Finalizer<TParam>(param, reason, callback);
		_Registry.Set(target, value2);
		return true;
	}

	public bool Unregister(TValue target)
	{
		if (!_Registry.TryGetValue(target, out Finalizer<TParam> value))
		{
			return false;
		}
		value.Dispose();
		return _Registry.Remove(target);
	}

	public void TrimExcess()
	{
		_Registry.TrimExcess();
	}
}

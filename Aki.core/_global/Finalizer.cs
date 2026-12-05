using System;
using UnrealEngine.Utils;

internal class Finalizer<TParam>
{
	private readonly TParam? _Param;

	private readonly string? _Reason;

	private Action<TParam?, string?>? _Callback;

	public void Dispose()
	{
		_Callback = null;
		GC.SuppressFinalize(this);
	}

	public Finalizer(TParam? param, string? reason, Action<TParam?, string?>? callback)
	{
		_Param = param;
		_Reason = reason;
		_Callback = callback;
	}

	~Finalizer()
	{
		try
		{
			_Callback?.Invoke(_Param, _Reason);
		}
		catch (Exception ex)
		{
			UnrealLogger.Error(ex.ToString());
		}
	}
}

using System;

public class TimerHandle : IStaticVariableResetter
{
	public readonly int Id;

	private static int Increment;

	private readonly TimerSystemInstance? Instance;

	static TimerHandle()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Increment = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Increment = 0;
	}

	public TimerHandle(TimerSystemInstance instance)
	{
		Instance = instance;
		Id = ++Increment;
	}

	public bool Valid()
	{
		return Instance?.Has(this) ?? false;
	}

	public bool Remove()
	{
		return Instance?.Remove(this) ?? false;
	}

	public void PendingRemove_FinalizerThread(string? reason)
	{
		Instance?.PendingRemove_FinalizerThread(this, reason);
	}

	public bool IsPause()
	{
		return Instance?.IsPause(this) ?? false;
	}

	public bool Pause()
	{
		return Instance?.Pause(this) ?? false;
	}

	public bool Resume()
	{
		return Instance?.Resume(this) ?? false;
	}

	public bool ChangeDilation(float dilation)
	{
		return Instance?.ChangeDilation(this, dilation) ?? false;
	}
}

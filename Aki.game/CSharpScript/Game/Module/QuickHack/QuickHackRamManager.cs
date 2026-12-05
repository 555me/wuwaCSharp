using System;

namespace CSharpScript.Game.Module.QuickHack;

public abstract class QuickHackRamManager
{
	protected int Param;

	protected Action<float>? OnCurrentRamChange;

	protected Action<float>? OnMaxRamChange;

	public virtual void Init(int param, Action<float>? onCurrentRamChange = null, Action<float>? onMaxRamChange = null)
	{
		Param = param;
		OnCurrentRamChange = onCurrentRamChange;
		OnMaxRamChange = onMaxRamChange;
	}

	public virtual void Clear()
	{
		Param = 0;
		OnCurrentRamChange = null;
		OnMaxRamChange = null;
	}

	public abstract float GetCurrentRam();

	public abstract float GetMaxRam();

	public abstract void ChangeRam(float addValue);
}

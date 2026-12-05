using System;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackFixRamManager : QuickHackRamManager
{
	private float MaxRam;

	private float CurrentRam;

	public override void Init(int param, Action<float>? onCurrentRamChange = null, Action<float>? onMaxRamChange = null)
	{
		base.Init(param, onCurrentRamChange, onMaxRamChange);
		CurrentRam = param;
		MaxRam = param;
	}

	public override void Clear()
	{
		base.Clear();
		MaxRam = 0f;
		CurrentRam = 0f;
	}

	public override float GetCurrentRam()
	{
		return CurrentRam;
	}

	public override float GetMaxRam()
	{
		return MaxRam;
	}

	public override void ChangeRam(float addValue)
	{
		CurrentRam += addValue;
		OnCurrentRamChange?.Invoke(CurrentRam);
	}
}

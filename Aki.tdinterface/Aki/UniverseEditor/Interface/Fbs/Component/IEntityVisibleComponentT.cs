using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityVisibleComponentT
{
	public bool Disabled { get; set; }

	public bool DelayChange { get; set; }

	public bool UseFadeEffect { get; set; }

	public bool UseCutEffect { get; set; }

	public bool UseHolographicEffect { get; set; }

	public List<IVisibleConditionGroupT> VisibleConditions { get; set; }

	public int CustomVisibleRange { get; set; }

	public ERuntimePlatformOptions TargetPlatform { get; set; }

	public byte NullMask { get; set; }

	public IEntityVisibleComponentT()
	{
		Disabled = false;
		DelayChange = false;
		UseFadeEffect = false;
		UseCutEffect = false;
		UseHolographicEffect = false;
		VisibleConditions = null;
		CustomVisibleRange = 0;
		TargetPlatform = ERuntimePlatformOptions.None;
		NullMask = 0;
	}
}

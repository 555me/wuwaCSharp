using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class EntityVisibleComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public bool DelayChange;

	public bool UseFadeEffect;

	public bool? UseCutEffect;

	public bool? UseHolographicEffect;

	public List<IVisibleConditionGroup> VisibleConditions;

	public int? CustomVisibleRange;

	public ERuntimePlatformOptions? TargetPlatform;
}

namespace Aki.TDConfigMgr.Component;

public class AttachTargetComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IAttachTarget? AttachTarget;

	public EAttachRuleType? PosRule;

	public EAttachRuleType? RotRule;

	public IAttachTiming? AttachTiming;
}

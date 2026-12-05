namespace Aki.TDConfigMgr.Component;

public class IMotorHookConfig_SetValue
{
	public IFaceToTargetMotorInteractConstraint? InteractConstraint;

	public float? Radius;

	public float? NonInteractiveInnerRadius;

	public IMotorHookEndDir? HookEndDir;

	public IMotorHookAcceleration? MotorHookAcceleration;

	public IHookLockScreenDetectTypeBase? ScreenDetectType;

	public bool? AutoExit;

	public IMotorHookPerformanceConfig? MotorHookPerformanceConfig;
}

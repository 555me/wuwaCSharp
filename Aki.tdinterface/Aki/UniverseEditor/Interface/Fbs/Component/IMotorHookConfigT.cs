namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorHookConfigT
{
	public IFaceToTargetMotorInteractConstraintT InteractConstraint { get; set; }

	public float Radius { get; set; }

	public float NonInteractiveInnerRadius { get; set; }

	public IMotorHookEndDirT HookEndDir { get; set; }

	public IMotorHookAccelerationT MotorHookAcceleration { get; set; }

	public THookLockScreenDetectTypeUnion ScreenDetectType { get; set; }

	public bool AutoExit { get; set; }

	public IMotorHookPerformanceConfigT MotorHookPerformanceConfig { get; set; }

	public byte NullMask { get; set; }

	public IMotorHookConfigT()
	{
		InteractConstraint = null;
		Radius = 0f;
		NonInteractiveInnerRadius = 0f;
		HookEndDir = null;
		MotorHookAcceleration = null;
		ScreenDetectType = null;
		AutoExit = false;
		MotorHookPerformanceConfig = null;
		NullMask = 0;
	}
}

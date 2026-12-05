using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorSlideComponentT
{
	public bool Disabled { get; set; }

	public IConditionGroupT EnableConditions { get; set; }

	public float MaxAngle { get; set; }

	public string MotorSlideDtName { get; set; }

	public byte NullMask { get; set; }

	public IMotorSlideComponentT()
	{
		Disabled = false;
		EnableConditions = null;
		MaxAngle = 0f;
		MotorSlideDtName = null;
		NullMask = 0;
	}
}

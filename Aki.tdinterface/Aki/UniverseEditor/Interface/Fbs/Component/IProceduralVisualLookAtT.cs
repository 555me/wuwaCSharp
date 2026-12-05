using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralVisualLookAtT
{
	public EProceduralVisualType Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public TLookAtTargetUnion Target { get; set; }

	public string RotateNode { get; set; }

	public float MaxAngleSpeed { get; set; }

	public ELookAtRotateMode RotateMode { get; set; }

	public EWorldAxisType ForwardDirection { get; set; }

	public ELookAtInvalidProcess InvalidProcess { get; set; }

	public byte NullMask { get; set; }

	public IProceduralVisualLookAtT()
	{
		Type = EProceduralVisualType.LookAt;
		Condition = null;
		Target = null;
		RotateNode = null;
		MaxAngleSpeed = 0f;
		RotateMode = ELookAtRotateMode.KeepInitialPitchRoll;
		ForwardDirection = EWorldAxisType.PositiveX;
		InvalidProcess = ELookAtInvalidProcess.Reset;
		NullMask = 0;
	}
}

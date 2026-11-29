using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSoarInWindFieldEnterWindFieldT
{
	public EMotorSoarInWindFieldControlType Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public IVectorInfoT Offset { get; set; }

	public float WindFieldDepth { get; set; }

	public float MaxAdditionalSpeed { get; set; }

	public string SpeedCurve { get; set; }

	public float SpeedTolerance { get; set; }

	public IMotorSoarInWindFieldEnterWindFieldT()
	{
		Type = EMotorSoarInWindFieldControlType.EnterWindField;
		Direction = null;
		Offset = null;
		WindFieldDepth = 0f;
		MaxAdditionalSpeed = 0f;
		SpeedCurve = null;
		SpeedTolerance = 0f;
	}
}

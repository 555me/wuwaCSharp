using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioDisableByAbsoluteRangeT
{
	public EMotorRadioDisableRangeType Type { get; set; }

	public TRangeUnion Range { get; set; }

	public int ExtraRange { get; set; }

	public IMotorRadioDisableByAbsoluteRangeT()
	{
		Type = EMotorRadioDisableRangeType.ByAreaId;
		Range = null;
		ExtraRange = 0;
	}
}

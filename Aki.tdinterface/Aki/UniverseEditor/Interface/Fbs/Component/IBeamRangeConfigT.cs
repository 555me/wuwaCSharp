using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamRangeConfigT
{
	public float Radius { get; set; }

	public float Length { get; set; }

	public IVectorInfoT PosOffset { get; set; }

	public IBeamRangeConfigT()
	{
		Radius = 0f;
		Length = 0f;
		PosOffset = null;
	}
}

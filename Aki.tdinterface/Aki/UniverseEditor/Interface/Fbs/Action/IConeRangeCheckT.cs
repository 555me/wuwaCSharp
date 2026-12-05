using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IConeRangeCheckT
{
	public ERangeCheckType Type { get; set; }

	public IVectorInfoT CenterOffset { get; set; }

	public float Radius { get; set; }

	public float Height { get; set; }

	public IConeRangeCheckT()
	{
		Type = ERangeCheckType.Cone;
		CenterOffset = null;
		Radius = 0f;
		Height = 0f;
	}
}

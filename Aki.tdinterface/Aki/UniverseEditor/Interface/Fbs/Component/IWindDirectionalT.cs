using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWindDirectionalT
{
	public EWindSourceType Type { get; set; }

	public IVectorInfoT Rot { get; set; }

	public List<IWindDirectionalStateGradeT> Grades { get; set; }

	public IWindDirectionalT()
	{
		Type = EWindSourceType.Directional;
		Rot = null;
		Grades = null;
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneInspectionPointT
{
	public IVectorInfoT InteractPointPos { get; set; }

	public List<IActionInfoT> ActionList { get; set; }

	public ISceneInspectionPointT()
	{
		InteractPointPos = null;
		ActionList = null;
	}
}

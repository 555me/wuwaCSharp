using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISceneInspection_SetValue
{
	public ESimpleGameplayType Type;

	public string SaveVarName;

	public List<ISceneInspectionPoint> InteractPoints;
}

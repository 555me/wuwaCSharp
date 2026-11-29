using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneInspectionT
{
	public ESimpleGameplayType Type { get; set; }

	public string SaveVarName { get; set; }

	public List<ISceneInspectionPointT> InteractPoints { get; set; }

	public ISceneInspectionT()
	{
		Type = ESimpleGameplayType.Cipher;
		SaveVarName = null;
		InteractPoints = null;
	}
}

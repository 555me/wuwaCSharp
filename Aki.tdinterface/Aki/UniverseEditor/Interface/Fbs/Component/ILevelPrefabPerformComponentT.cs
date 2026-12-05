using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelPrefabPerformComponentT
{
	public bool Disabled { get; set; }

	public List<ITowardEntityConfigT> TowardEntity { get; set; }

	public ILevelPrefabParamsConfigT PrefabParams { get; set; }

	public List<IPrefabCompTransformT> CompTransform { get; set; }

	public byte NullMask { get; set; }

	public ILevelPrefabPerformComponentT()
	{
		Disabled = false;
		TowardEntity = null;
		PrefabParams = null;
		CompTransform = null;
		NullMask = 0;
	}
}

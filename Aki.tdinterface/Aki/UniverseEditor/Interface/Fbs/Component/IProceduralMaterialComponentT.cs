using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralMaterialComponentT
{
	public bool Disabled { get; set; }

	public List<ICustomPrimitiveDataConfigT> ProceduralMaterialConfigs { get; set; }

	public byte NullMask { get; set; }

	public IProceduralMaterialComponentT()
	{
		Disabled = false;
		ProceduralMaterialConfigs = null;
		NullMask = 0;
	}
}

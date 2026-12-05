using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomPrimitiveDataConfigT
{
	public EProceduralMaterialType Type { get; set; }

	public List<ICustomPrimitiveMappingT> PrimitiveConfigs { get; set; }

	public bool IsChildEffective { get; set; }

	public byte NullMask { get; set; }

	public ICustomPrimitiveDataConfigT()
	{
		Type = EProceduralMaterialType.CustomPrimitiveData;
		PrimitiveConfigs = null;
		IsChildEffective = false;
		NullMask = 0;
	}
}

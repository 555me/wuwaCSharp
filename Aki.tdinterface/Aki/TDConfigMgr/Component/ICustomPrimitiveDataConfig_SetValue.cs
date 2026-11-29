using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ICustomPrimitiveDataConfig_SetValue
{
	public EProceduralMaterialType Type;

	public List<ICustomPrimitiveMapping> PrimitiveConfigs;

	public bool? IsChildEffective;
}

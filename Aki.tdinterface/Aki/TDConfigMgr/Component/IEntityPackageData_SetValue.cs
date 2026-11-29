using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IEntityPackageData_SetValue
{
	public int? PackagedLevelId;

	public int? PackageEntityId;

	public List<IEntityPackageNode>? PackageTree;
}

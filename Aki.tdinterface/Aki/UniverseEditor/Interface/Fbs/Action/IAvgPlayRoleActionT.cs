using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAvgPlayRoleActionT
{
	public List<IAvgPlayRoleActionItemT> RoleActionList { get; set; }

	public IAvgPlayRoleActionT()
	{
		RoleActionList = null;
	}
}

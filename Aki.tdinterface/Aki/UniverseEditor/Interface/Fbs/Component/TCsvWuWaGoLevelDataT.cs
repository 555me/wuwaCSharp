using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TCsvWuWaGoLevelDataT
{
	public string Key { get; set; }

	public List<IWuWaGoGridDataT> GridDatas { get; set; }

	public List<IWuWaGoRoleInfoT> RoleList { get; set; }

	public TCsvWuWaGoLevelDataT()
	{
		Key = null;
		GridDatas = null;
		RoleList = null;
	}
}

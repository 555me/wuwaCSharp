using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoLevelDataT
{
	public string Key { get; set; }

	public List<IWuWaGoGridDataT> GridDatas { get; set; }

	public List<IWuWaGoRoleInfoT> RoleInfos { get; set; }

	public IWuWaGoLevelDataT()
	{
		Key = null;
		GridDatas = null;
		RoleInfos = null;
	}
}

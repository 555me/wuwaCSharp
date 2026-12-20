using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeInit_SetValue
{
	public ESubScreenOperationType Type;

	public List<ISubScreenInitData> InitConfigs;

	public bool? EnableExtraStreamingSource;

	public int? StreamingSourcePosEntityId;
}

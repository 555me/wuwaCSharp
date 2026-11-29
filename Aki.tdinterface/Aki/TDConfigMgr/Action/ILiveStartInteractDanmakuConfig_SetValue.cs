using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILiveStartInteractDanmakuConfig_SetValue
{
	public ELiveDanmakuOperationType Type;

	public List<ILiveInteractDanmakuListenerGroup> ListenerGroups;
}

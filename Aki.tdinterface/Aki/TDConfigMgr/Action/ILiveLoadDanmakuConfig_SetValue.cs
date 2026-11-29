using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILiveLoadDanmakuConfig_SetValue
{
	public ELiveDanmakuOperationType Type;

	public List<ILiveDanmakuPool> DanmakuPools;

	public float? SendInterval;

	public int? TrackCount;

	public ELiveDanmakuLinkType LinkType;
}

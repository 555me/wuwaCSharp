using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveLoadDanmakuConfigT
{
	public ELiveDanmakuOperationType Type { get; set; }

	public List<ILiveDanmakuPoolT> DanmakuPools { get; set; }

	public float SendInterval { get; set; }

	public int TrackCount { get; set; }

	public ELiveDanmakuLinkType LinkType { get; set; }

	public byte NullMask { get; set; }

	public ILiveLoadDanmakuConfigT()
	{
		Type = ELiveDanmakuOperationType.Load;
		DanmakuPools = null;
		SendInterval = 0f;
		TrackCount = 0;
		LinkType = ELiveDanmakuLinkType.KeepCurrent;
		NullMask = 0;
	}
}

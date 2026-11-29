using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveStartInteractDanmakuConfigT
{
	public ELiveDanmakuOperationType Type { get; set; }

	public List<ILiveInteractDanmakuListenerGroupT> ListenerGroups { get; set; }

	public ILiveStartInteractDanmakuConfigT()
	{
		Type = ELiveDanmakuOperationType.Load;
		ListenerGroups = null;
	}
}

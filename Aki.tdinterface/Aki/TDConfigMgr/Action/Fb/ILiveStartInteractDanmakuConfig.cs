using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveStartInteractDanmakuConfig : ILiveDanmakuOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveStartInteractDanmakuConfig Instance;

	private List<ILiveInteractDanmakuListenerGroup> _ListenerGroupsCache;

	private bool _ListenerGroupsInited;

	public override ELiveDanmakuOperationType Type => (ELiveDanmakuOperationType)Instance.Type;

	public virtual List<ILiveInteractDanmakuListenerGroup> ListenerGroups
	{
		get
		{
			if (_ListenerGroupsInited)
			{
				return _ListenerGroupsCache;
			}
			_ListenerGroupsInited = true;
			int listenerGroupsLength = Instance.ListenerGroupsLength;
			_ListenerGroupsCache = new List<ILiveInteractDanmakuListenerGroup>(listenerGroupsLength);
			for (int i = 0; i < listenerGroupsLength; i++)
			{
				_ListenerGroupsCache.Add(ILiveInteractDanmakuListenerGroup.Create(Instance.ListenerGroups(i)));
			}
			return _ListenerGroupsCache;
		}
	}

	public static ILiveStartInteractDanmakuConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveStartInteractDanmakuConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveStartInteractDanmakuConfig
		{
			Instance = instance.Value
		};
	}
}

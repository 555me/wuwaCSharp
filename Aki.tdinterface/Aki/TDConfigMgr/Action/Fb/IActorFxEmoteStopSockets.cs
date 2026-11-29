using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmoteStopSockets : IActorFxEmoteStopSubType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopSockets Instance;

	private List<string> _SocketsCache;

	private bool _SocketsInited;

	public override EActorFxEmoteStopSubType Type => (EActorFxEmoteStopSubType)Instance.Type;

	public virtual List<string> Sockets
	{
		get
		{
			if (_SocketsInited)
			{
				return _SocketsCache;
			}
			_SocketsInited = true;
			int socketsLength = Instance.SocketsLength;
			_SocketsCache = new List<string>(socketsLength);
			for (int i = 0; i < socketsLength; i++)
			{
				_SocketsCache.Add(Instance.Sockets(i));
			}
			return _SocketsCache;
		}
	}

	public static IActorFxEmoteStopSockets Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmoteStopSockets? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmoteStopSockets
		{
			Instance = instance.Value
		};
	}
}

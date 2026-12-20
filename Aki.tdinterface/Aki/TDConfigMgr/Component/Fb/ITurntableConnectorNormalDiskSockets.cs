using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITurntableConnectorNormalDiskSockets : ITurntableConnectorDiskSocketsBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorNormalDiskSockets Instance;

	private List<ITurntableConnectorDiskSocket> _SocketsCache;

	private bool _SocketsInited;

	public override ETurntableConnectorDiskLayout Type => (ETurntableConnectorDiskLayout)Instance.Type;

	public virtual List<ITurntableConnectorDiskSocket> Sockets
	{
		get
		{
			if (_SocketsInited)
			{
				return _SocketsCache;
			}
			_SocketsInited = true;
			int socketsLength = Instance.SocketsLength;
			_SocketsCache = new List<ITurntableConnectorDiskSocket>(socketsLength);
			for (int i = 0; i < socketsLength; i++)
			{
				_SocketsCache.Add(ITurntableConnectorDiskSocket.Create(Instance.Sockets(i)));
			}
			return _SocketsCache;
		}
	}

	public static ITurntableConnectorNormalDiskSockets Create(Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorNormalDiskSockets? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableConnectorNormalDiskSockets
		{
			Instance = instance.Value
		};
	}
}

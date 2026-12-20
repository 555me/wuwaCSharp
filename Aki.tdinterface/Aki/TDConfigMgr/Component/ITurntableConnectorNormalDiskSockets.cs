using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITurntableConnectorNormalDiskSockets : ITurntableConnectorDiskSocketsBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ITurntableConnectorNormalDiskSockets? FbInstance;

	protected new ITurntableConnectorNormalDiskSockets_SetValue? PocoInterface;

	private List<ITurntableConnectorDiskSocket> _SocketsCache;

	private bool _SocketsInited;

	public override ETurntableConnectorDiskLayout Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorDiskLayout.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ITurntableConnectorDiskSocket> Sockets
	{
		get
		{
			if (_SocketsInited)
			{
				return _SocketsCache;
			}
			_SocketsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITurntableConnectorDiskSocket> sockets = FbInstance.Sockets;
				if (sockets != null)
				{
					_SocketsCache = new List<ITurntableConnectorDiskSocket>(sockets.Count);
					for (int i = 0; i < sockets.Count; i++)
					{
						_SocketsCache.Add(ITurntableConnectorDiskSocket.Create(sockets[i]));
					}
				}
			}
			else
			{
				_SocketsCache = PocoInterface?.Sockets;
			}
			return _SocketsCache;
		}
		set
		{
			GetOrCreatePoco().Sockets = value;
			_SocketsInited = false;
		}
	}

	private ITurntableConnectorNormalDiskSockets_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableConnectorNormalDiskSockets_SetValue());
	}

	public static ITurntableConnectorNormalDiskSockets Create(Aki.TDConfigMgr.Component.Fb.ITurntableConnectorNormalDiskSockets? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableConnectorNormalDiskSockets
		{
			FbInstance = instance
		};
	}

	public static ITurntableConnectorNormalDiskSockets CreateFromSetValue(ITurntableConnectorNormalDiskSockets_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableConnectorNormalDiskSockets
		{
			PocoInterface = value
		};
	}

	public new ITurntableConnectorNormalDiskSockets_SetValue ToSetValue()
	{
		return new ITurntableConnectorNormalDiskSockets_SetValue
		{
			Type = Type,
			Sockets = Sockets
		};
	}
}

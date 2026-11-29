using System.Net.Sockets;

namespace System.Net;

public abstract class EndPoint
{
	public virtual AddressFamily AddressFamily
	{
		get
		{
			throw NotImplemented.ByDesignWithMessage(SR.net_PropertyNotImplementedException);
		}
	}

	public virtual SocketAddress Serialize()
	{
		throw NotImplemented.ByDesignWithMessage(SR.net_MethodNotImplementedException);
	}

	public virtual EndPoint Create(SocketAddress socketAddress)
	{
		throw NotImplemented.ByDesignWithMessage(SR.net_MethodNotImplementedException);
	}
}

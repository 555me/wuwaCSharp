using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPathAdvanceReceiver
{
	protected Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceReceiver? FbInstance;

	protected IConnectorPathAdvanceReceiver_SetValue? PocoInterface;

	public virtual string ConnectedState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConnectedState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ConnectedState;
		}
		set
		{
			GetOrCreatePoco().ConnectedState = value;
		}
	}

	public virtual string DisconnectedState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisconnectedState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.DisconnectedState;
		}
		set
		{
			GetOrCreatePoco().DisconnectedState = value;
		}
	}

	private IConnectorPathAdvanceReceiver_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorPathAdvanceReceiver 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorPathAdvanceReceiver_SetValue());
	}

	public static IConnectorPathAdvanceReceiver Create(Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceReceiver? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceReceiver
		{
			FbInstance = instance
		};
	}

	public static IConnectorPathAdvanceReceiver CreateFromSetValue(IConnectorPathAdvanceReceiver_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceReceiver
		{
			PocoInterface = value
		};
	}

	public IConnectorPathAdvanceReceiver_SetValue ToSetValue()
	{
		return new IConnectorPathAdvanceReceiver_SetValue
		{
			ConnectedState = ConnectedState,
			DisconnectedState = DisconnectedState
		};
	}
}

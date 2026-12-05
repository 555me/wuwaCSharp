using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ConnectorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ConnectorComponent? FbInstance;

	protected new ConnectorComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IConnectorLogicType LogicType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LogicType;
			}
			return PocoInterface?.LogicType;
		}
		set
		{
			GetOrCreatePoco().LogicType = value;
		}
	}

	private ConnectorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ConnectorComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ConnectorComponent_SetValue());
	}

	public static ConnectorComponent Create(Aki.TDConfigMgr.Component.Fb.ConnectorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ConnectorComponent
		{
			FbInstance = instance
		};
	}

	public static ConnectorComponent CreateFromSetValue(ConnectorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ConnectorComponent
		{
			PocoInterface = value
		};
	}

	public new ConnectorComponent_SetValue ToSetValue()
	{
		return new ConnectorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			LogicType = LogicType
		};
	}
}

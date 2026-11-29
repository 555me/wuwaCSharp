using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITurntableConnectorUiGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ITurntableConnectorUiGameplay? FbInstance;

	protected new ITurntableConnectorUiGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ITurntableConnectorUiGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITurntableConnectorUiGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableConnectorUiGameplay_SetValue());
	}

	public static ITurntableConnectorUiGameplay Create(Aki.TDConfigMgr.Action.Fb.ITurntableConnectorUiGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableConnectorUiGameplay
		{
			FbInstance = instance
		};
	}

	public static ITurntableConnectorUiGameplay CreateFromSetValue(ITurntableConnectorUiGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableConnectorUiGameplay
		{
			PocoInterface = value
		};
	}

	public new ITurntableConnectorUiGameplay_SetValue ToSetValue()
	{
		return new ITurntableConnectorUiGameplay_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}

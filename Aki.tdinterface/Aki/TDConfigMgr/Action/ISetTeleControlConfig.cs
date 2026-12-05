using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetTeleControlConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISetTeleControlConfig? FbInstance;

	protected ISetTeleControlConfig_SetValue? PocoInterface;

	public virtual ESetTeleControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetTeleControlType.OpenGravity;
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

	private ISetTeleControlConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetTeleControlConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetTeleControlConfig_SetValue());
	}

	public static ISetTeleControlConfig Create(Aki.TDConfigMgr.Action.Fb.ISetTeleControlConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetTeleControlConfig
		{
			FbInstance = instance
		};
	}

	public static ISetTeleControlConfig CreateFromSetValue(ISetTeleControlConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetTeleControlConfig
		{
			PocoInterface = value
		};
	}

	public ISetTeleControlConfig_SetValue ToSetValue()
	{
		return new ISetTeleControlConfig_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}

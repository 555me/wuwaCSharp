using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResetEntityConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IResetEntityConfig? FbInstance;

	protected IResetEntityConfig_SetValue? PocoInterface;

	public virtual EResetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetEntityType.TeleControl;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResetEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetEntityConfig_SetValue());
	}

	public static IResetEntityConfig Create(Aki.TDConfigMgr.Action.Fb.IResetEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetEntityConfig
		{
			FbInstance = instance
		};
	}

	public static IResetEntityConfig CreateFromSetValue(IResetEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetEntityConfig
		{
			PocoInterface = value
		};
	}

	public IResetEntityConfig_SetValue ToSetValue()
	{
		return new IResetEntityConfig_SetValue
		{
			Type = Type
		};
	}
}

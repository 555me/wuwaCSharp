using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICreatePrefabConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ICreatePrefabConfig? FbInstance;

	protected ICreatePrefabConfig_SetValue? PocoInterface;

	public virtual ECreatePrefabType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECreatePrefabType.PrefabId;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICreatePrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICreatePrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICreatePrefabConfig_SetValue());
	}

	public static ICreatePrefabConfig Create(Aki.TDConfigMgr.Action.Fb.ICreatePrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICreatePrefabConfig
		{
			FbInstance = instance
		};
	}

	public static ICreatePrefabConfig CreateFromSetValue(ICreatePrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICreatePrefabConfig
		{
			PocoInterface = value
		};
	}

	public ICreatePrefabConfig_SetValue ToSetValue()
	{
		return new ICreatePrefabConfig_SetValue
		{
			Type = Type
		};
	}
}

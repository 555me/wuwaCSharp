using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoleTowerPrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IRoleTowerPrefabConfig? FbInstance;

	protected new IRoleTowerPrefabConfig_SetValue? PocoInterface;

	public override ECreatePrefabType Type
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

	private IRoleTowerPrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerPrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerPrefabConfig_SetValue());
	}

	public static IRoleTowerPrefabConfig Create(Aki.TDConfigMgr.Action.Fb.IRoleTowerPrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerPrefabConfig
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerPrefabConfig CreateFromSetValue(IRoleTowerPrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerPrefabConfig
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerPrefabConfig_SetValue ToSetValue()
	{
		return new IRoleTowerPrefabConfig_SetValue
		{
			Type = Type
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlashTowerPrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISlashTowerPrefabConfig? FbInstance;

	protected new ISlashTowerPrefabConfig_SetValue? PocoInterface;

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

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	private ISlashTowerPrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlashTowerPrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlashTowerPrefabConfig_SetValue());
	}

	public static ISlashTowerPrefabConfig Create(Aki.TDConfigMgr.Action.Fb.ISlashTowerPrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlashTowerPrefabConfig
		{
			FbInstance = instance
		};
	}

	public static ISlashTowerPrefabConfig CreateFromSetValue(ISlashTowerPrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlashTowerPrefabConfig
		{
			PocoInterface = value
		};
	}

	public new ISlashTowerPrefabConfig_SetValue ToSetValue()
	{
		return new ISlashTowerPrefabConfig_SetValue
		{
			Type = Type,
			Index = Index
		};
	}
}

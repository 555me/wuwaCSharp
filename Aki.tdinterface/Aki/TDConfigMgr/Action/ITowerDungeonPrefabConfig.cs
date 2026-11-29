using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITowerDungeonPrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ITowerDungeonPrefabConfig? FbInstance;

	protected new ITowerDungeonPrefabConfig_SetValue? PocoInterface;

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

	private ITowerDungeonPrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITowerDungeonPrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITowerDungeonPrefabConfig_SetValue());
	}

	public static ITowerDungeonPrefabConfig Create(Aki.TDConfigMgr.Action.Fb.ITowerDungeonPrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITowerDungeonPrefabConfig
		{
			FbInstance = instance
		};
	}

	public static ITowerDungeonPrefabConfig CreateFromSetValue(ITowerDungeonPrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITowerDungeonPrefabConfig
		{
			PocoInterface = value
		};
	}

	public new ITowerDungeonPrefabConfig_SetValue ToSetValue()
	{
		return new ITowerDungeonPrefabConfig_SetValue
		{
			Type = Type,
			Index = Index
		};
	}
}

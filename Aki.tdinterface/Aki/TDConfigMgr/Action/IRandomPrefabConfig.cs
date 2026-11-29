using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRandomPrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IRandomPrefabConfig? FbInstance;

	protected new IRandomPrefabConfig_SetValue? PocoInterface;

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

	public virtual int RandomPrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RandomPrefabId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RandomPrefabId;
		}
		set
		{
			GetOrCreatePoco().RandomPrefabId = value;
		}
	}

	private IRandomPrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomPrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomPrefabConfig_SetValue());
	}

	public static IRandomPrefabConfig Create(Aki.TDConfigMgr.Action.Fb.IRandomPrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomPrefabConfig
		{
			FbInstance = instance
		};
	}

	public static IRandomPrefabConfig CreateFromSetValue(IRandomPrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomPrefabConfig
		{
			PocoInterface = value
		};
	}

	public new IRandomPrefabConfig_SetValue ToSetValue()
	{
		return new IRandomPrefabConfig_SetValue
		{
			Type = Type,
			RandomPrefabId = RandomPrefabId
		};
	}
}

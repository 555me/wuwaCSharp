using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoguePrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IRoguePrefabConfig? FbInstance;

	protected new IRoguePrefabConfig_SetValue? PocoInterface;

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

	private IRoguePrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoguePrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoguePrefabConfig_SetValue());
	}

	public static IRoguePrefabConfig Create(Aki.TDConfigMgr.Action.Fb.IRoguePrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoguePrefabConfig
		{
			FbInstance = instance
		};
	}

	public static IRoguePrefabConfig CreateFromSetValue(IRoguePrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoguePrefabConfig
		{
			PocoInterface = value
		};
	}

	public new IRoguePrefabConfig_SetValue ToSetValue()
	{
		return new IRoguePrefabConfig_SetValue
		{
			Type = Type,
			Index = Index
		};
	}
}

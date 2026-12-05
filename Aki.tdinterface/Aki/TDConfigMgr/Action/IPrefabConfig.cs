using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPrefabConfig : ICreatePrefabConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IPrefabConfig? FbInstance;

	protected new IPrefabConfig_SetValue? PocoInterface;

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

	public virtual int PrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PrefabId;
		}
		set
		{
			GetOrCreatePoco().PrefabId = value;
		}
	}

	private IPrefabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPrefabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPrefabConfig_SetValue());
	}

	public static IPrefabConfig Create(Aki.TDConfigMgr.Action.Fb.IPrefabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPrefabConfig
		{
			FbInstance = instance
		};
	}

	public static IPrefabConfig CreateFromSetValue(IPrefabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPrefabConfig
		{
			PocoInterface = value
		};
	}

	public new IPrefabConfig_SetValue ToSetValue()
	{
		return new IPrefabConfig_SetValue
		{
			Type = Type,
			PrefabId = PrefabId
		};
	}
}

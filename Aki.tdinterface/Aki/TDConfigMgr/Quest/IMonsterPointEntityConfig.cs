using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMonsterPointEntityConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IMonsterPointEntityConfig? FbInstance;

	protected IMonsterPointEntityConfig_SetValue? PocoInterface;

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

	public virtual int Point
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Point;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Point;
		}
		set
		{
			GetOrCreatePoco().Point = value;
		}
	}

	private IMonsterPointEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterPointEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterPointEntityConfig_SetValue());
	}

	public static IMonsterPointEntityConfig Create(Aki.TDConfigMgr.Quest.Fb.IMonsterPointEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterPointEntityConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterPointEntityConfig CreateFromSetValue(IMonsterPointEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterPointEntityConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterPointEntityConfig_SetValue ToSetValue()
	{
		return new IMonsterPointEntityConfig_SetValue
		{
			EntityId = EntityId,
			Point = Point
		};
	}
}

using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMonsterHpPointEntityConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IMonsterHpPointEntityConfig? FbInstance;

	protected IMonsterHpPointEntityConfig_SetValue? PocoInterface;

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

	public virtual int PointOfEveryOnePercentHp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PointOfEveryOnePercentHp;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PointOfEveryOnePercentHp;
		}
		set
		{
			GetOrCreatePoco().PointOfEveryOnePercentHp = value;
		}
	}

	private IMonsterHpPointEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterHpPointEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterHpPointEntityConfig_SetValue());
	}

	public static IMonsterHpPointEntityConfig Create(Aki.TDConfigMgr.Quest.Fb.IMonsterHpPointEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterHpPointEntityConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterHpPointEntityConfig CreateFromSetValue(IMonsterHpPointEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterHpPointEntityConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterHpPointEntityConfig_SetValue ToSetValue()
	{
		return new IMonsterHpPointEntityConfig_SetValue
		{
			EntityId = EntityId,
			PointOfEveryOnePercentHp = PointOfEveryOnePercentHp
		};
	}
}

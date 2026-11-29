using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKillSingleMonster
{
	protected Aki.TDConfigMgr.Quest.Fb.IKillSingleMonster? FbInstance;

	protected IKillSingleMonster_SetValue? PocoInterface;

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

	public virtual int AddTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AddTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AddTime;
		}
		set
		{
			GetOrCreatePoco().AddTime = value;
		}
	}

	private IKillSingleMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKillSingleMonster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKillSingleMonster_SetValue());
	}

	public static IKillSingleMonster Create(Aki.TDConfigMgr.Quest.Fb.IKillSingleMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKillSingleMonster
		{
			FbInstance = instance
		};
	}

	public static IKillSingleMonster CreateFromSetValue(IKillSingleMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKillSingleMonster
		{
			PocoInterface = value
		};
	}

	public IKillSingleMonster_SetValue ToSetValue()
	{
		return new IKillSingleMonster_SetValue
		{
			EntityId = EntityId,
			AddTime = AddTime
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTagConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISetBattleTagConfig? FbInstance;

	protected ISetBattleTagConfig_SetValue? PocoInterface;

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

	public virtual int TagConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TagConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TagConfigId;
		}
		set
		{
			GetOrCreatePoco().TagConfigId = value;
		}
	}

	public virtual int? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private ISetBattleTagConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetBattleTagConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetBattleTagConfig_SetValue());
	}

	public static ISetBattleTagConfig Create(Aki.TDConfigMgr.Action.Fb.ISetBattleTagConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetBattleTagConfig
		{
			FbInstance = instance
		};
	}

	public static ISetBattleTagConfig CreateFromSetValue(ISetBattleTagConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetBattleTagConfig
		{
			PocoInterface = value
		};
	}

	public ISetBattleTagConfig_SetValue ToSetValue()
	{
		return new ISetBattleTagConfig_SetValue
		{
			EntityId = EntityId,
			TagConfigId = TagConfigId,
			DelayTime = DelayTime
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISendBattleEventsForMonsterSummonConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISendBattleEventsForMonsterSummonConfig? FbInstance;

	protected ISendBattleEventsForMonsterSummonConfig_SetValue? PocoInterface;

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

	private ISendBattleEventsForMonsterSummonConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISendBattleEventsForMonsterSummonConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISendBattleEventsForMonsterSummonConfig_SetValue());
	}

	public static ISendBattleEventsForMonsterSummonConfig Create(Aki.TDConfigMgr.Action.Fb.ISendBattleEventsForMonsterSummonConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummonConfig
		{
			FbInstance = instance
		};
	}

	public static ISendBattleEventsForMonsterSummonConfig CreateFromSetValue(ISendBattleEventsForMonsterSummonConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummonConfig
		{
			PocoInterface = value
		};
	}

	public ISendBattleEventsForMonsterSummonConfig_SetValue ToSetValue()
	{
		return new ISendBattleEventsForMonsterSummonConfig_SetValue
		{
			TagConfigId = TagConfigId,
			DelayTime = DelayTime
		};
	}
}

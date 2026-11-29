using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestRewardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestRewardConfig? FbInstance;

	protected IQuestRewardConfig_SetValue? PocoInterface;

	private IItemGetUiConfigSpecialQuest _UiConfigCache;

	private bool _UiConfigInited;

	public virtual int RewardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RewardId;
		}
		set
		{
			GetOrCreatePoco().RewardId = value;
		}
	}

	public virtual EItemGetUiType? RewardGetUiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardGetUiType;
			}
			return PocoInterface?.RewardGetUiType;
		}
		set
		{
			GetOrCreatePoco().RewardGetUiType = value;
		}
	}

	public virtual IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			if (_UiConfigInited)
			{
				return _UiConfigCache;
			}
			_UiConfigInited = true;
			if (FbInstance != null)
			{
				_UiConfigCache = IItemGetUiConfigSpecialQuest.Create(FbInstance.UiConfig);
			}
			else
			{
				_UiConfigCache = PocoInterface?.UiConfig;
			}
			return _UiConfigCache;
		}
		set
		{
			GetOrCreatePoco().UiConfig = value;
			_UiConfigInited = false;
		}
	}

	private IQuestRewardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestRewardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestRewardConfig_SetValue());
	}

	public static IQuestRewardConfig Create(Aki.TDConfigMgr.Quest.Fb.IQuestRewardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestRewardConfig
		{
			FbInstance = instance
		};
	}

	public static IQuestRewardConfig CreateFromSetValue(IQuestRewardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestRewardConfig
		{
			PocoInterface = value
		};
	}

	public IQuestRewardConfig_SetValue ToSetValue()
	{
		return new IQuestRewardConfig_SetValue
		{
			RewardId = RewardId,
			RewardGetUiType = RewardGetUiType,
			UiConfig = UiConfig
		};
	}
}

using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestRewardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRewardConfig Instance;

	private Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigSpecialQuest? _UiConfigCache;

	private bool _UiConfigInited;

	public virtual int RewardId => Instance.RewardId;

	public virtual EItemGetUiType? RewardGetUiType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EItemGetUiType)Instance.RewardGetUiType;
		}
	}

	public virtual Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			if (_UiConfigInited)
			{
				return _UiConfigCache;
			}
			_UiConfigInited = true;
			_UiConfigCache = Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigSpecialQuest.Create(Instance.UiConfig);
			return _UiConfigCache;
		}
	}

	public static IQuestRewardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRewardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestRewardConfig
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRewardRefreshConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRewardRefreshConfig Instance;

	private Aki.TDConfigMgr.Component.IRefreshConditionBase _RefreshConditionCache;

	private bool _RefreshConditionInited;

	private Aki.TDConfigMgr.Component.IRefreshRule _RefreshTypeCache;

	private bool _RefreshTypeInited;

	public virtual Aki.TDConfigMgr.Component.IRefreshConditionBase RefreshCondition
	{
		get
		{
			if (_RefreshConditionInited)
			{
				return _RefreshConditionCache;
			}
			_RefreshConditionInited = true;
			_RefreshConditionCache = ComponentReadHelper.ReadIRewardRefreshConfig_RefreshCondition(Instance);
			return _RefreshConditionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IRefreshRule RefreshType
	{
		get
		{
			if (_RefreshTypeInited)
			{
				return _RefreshTypeCache;
			}
			_RefreshTypeInited = true;
			_RefreshTypeCache = ComponentReadHelper.ReadIRewardRefreshConfig_RefreshType(Instance);
			return _RefreshTypeCache;
		}
	}

	public virtual int? MaxCount
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxCount;
		}
	}

	public static IRewardRefreshConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IRewardRefreshConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRewardRefreshConfig
		{
			Instance = instance.Value
		};
	}
}

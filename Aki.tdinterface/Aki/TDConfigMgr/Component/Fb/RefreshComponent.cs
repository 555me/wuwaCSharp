using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RefreshComponent : IComponentBase
{
	private IRefreshComponent Instance;

	private Aki.TDConfigMgr.Component.IRefreshRule _RefreshRuleCache;

	private bool _RefreshRuleInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IRefreshRule RefreshRule
	{
		get
		{
			if (_RefreshRuleInited)
			{
				return _RefreshRuleCache;
			}
			_RefreshRuleInited = true;
			_RefreshRuleCache = ComponentReadHelper.ReadRefreshComponent_RefreshRule(Instance);
			return _RefreshRuleCache;
		}
	}

	public virtual bool? IsDisableRefreshAfterDroppingReward
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDisableRefreshAfterDroppingReward;
		}
	}

	public virtual bool? IsResetOnDungeonRestart
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsResetOnDungeonRestart;
		}
	}

	public static RefreshComponent Create(IRefreshComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RefreshComponent
		{
			Instance = instance.Value
		};
	}
}

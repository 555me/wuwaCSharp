using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RefreshGroupComponent : IComponentBase
{
	private IRefreshGroupComponent Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private Aki.TDConfigMgr.Component.IRefreshContent _RefreshContentCache;

	private bool _RefreshContentInited;

	private Aki.TDConfigMgr.Component.IRefreshRule _RefreshRuleCache;

	private bool _RefreshRuleInited;

	private IStateChangeConfig? _StateChangeConfigCache;

	private bool _StateChangeConfigInited;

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

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IRefreshContent RefreshContent
	{
		get
		{
			if (_RefreshContentInited)
			{
				return _RefreshContentCache;
			}
			_RefreshContentInited = true;
			_RefreshContentCache = ComponentReadHelper.ReadRefreshGroupComponent_RefreshContent(Instance);
			return _RefreshContentCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IRefreshRule RefreshRule
	{
		get
		{
			if (_RefreshRuleInited)
			{
				return _RefreshRuleCache;
			}
			_RefreshRuleInited = true;
			_RefreshRuleCache = ComponentReadHelper.ReadRefreshGroupComponent_RefreshRule(Instance);
			return _RefreshRuleCache;
		}
	}

	public virtual IStateChangeConfig? StateChangeConfig
	{
		get
		{
			if (_StateChangeConfigInited)
			{
				return _StateChangeConfigCache;
			}
			_StateChangeConfigInited = true;
			_StateChangeConfigCache = IStateChangeConfig.Create(Instance.StateChangeConfig);
			return _StateChangeConfigCache;
		}
	}

	public static RefreshGroupComponent Create(IRefreshGroupComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RefreshGroupComponent
		{
			Instance = instance.Value
		};
	}
}

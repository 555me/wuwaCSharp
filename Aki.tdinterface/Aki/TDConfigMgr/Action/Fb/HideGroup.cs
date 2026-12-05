using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HideGroup : ActionParams
{
	private IHideGroup Instance;

	private Aki.TDConfigMgr.Action.IHideGroupType _HideConfigCache;

	private bool _HideConfigInited;

	public virtual string GroupKey => Instance.GroupKey;

	public virtual Aki.TDConfigMgr.Action.IHideGroupType HideConfig
	{
		get
		{
			if (_HideConfigInited)
			{
				return _HideConfigCache;
			}
			_HideConfigInited = true;
			_HideConfigCache = ActionReadHelper.ReadHideGroup_HideConfig(Instance);
			return _HideConfigCache;
		}
	}

	public virtual bool? IsHidePasserByNpc
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsHidePasserByNpc;
		}
	}

	public static HideGroup Create(IHideGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HideGroup
		{
			Instance = instance.Value
		};
	}
}

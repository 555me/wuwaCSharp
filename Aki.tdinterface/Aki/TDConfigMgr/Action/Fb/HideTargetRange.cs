using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HideTargetRange : ActionParams
{
	private IHideTargetRange Instance;

	private Aki.TDConfigMgr.Action.IHideRangeType _HideConfigCache;

	private bool _HideConfigInited;

	public virtual int RangeEntity => Instance.RangeEntity;

	public virtual Aki.TDConfigMgr.Action.IHideRangeType HideConfig
	{
		get
		{
			if (_HideConfigInited)
			{
				return _HideConfigCache;
			}
			_HideConfigInited = true;
			_HideConfigCache = ActionReadHelper.ReadHideTargetRange_HideConfig(Instance);
			return _HideConfigCache;
		}
	}

	public virtual bool? IsHideSimpleNpc
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsHideSimpleNpc;
		}
	}

	public virtual bool? IsHidePasserByNpc
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsHidePasserByNpc;
		}
	}

	public static HideTargetRange Create(IHideTargetRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HideTargetRange
		{
			Instance = instance.Value
		};
	}
}

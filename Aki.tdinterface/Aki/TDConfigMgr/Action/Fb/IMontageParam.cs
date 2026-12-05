using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMontageParam
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMontageParam Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			_MontageIdCache = IMontageId.Create(Instance.MontageId);
			return _MontageIdCache;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsLoop;
		}
	}

	public virtual bool? KeepPose
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.KeepPose;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static IMontageParam Create(Aki.UniverseEditor.Interface.Fbs.Action.IMontageParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMontageParam
		{
			Instance = instance.Value
		};
	}
}

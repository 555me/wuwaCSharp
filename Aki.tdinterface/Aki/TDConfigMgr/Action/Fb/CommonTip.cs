using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CommonTip : ActionParams
{
	private ICommonTip Instance;

	private Aki.TDConfigMgr.Action.ICommonTipType _TipOptionCache;

	private bool _TipOptionInited;

	public virtual Aki.TDConfigMgr.Action.ICommonTipType TipOption
	{
		get
		{
			if (_TipOptionInited)
			{
				return _TipOptionCache;
			}
			_TipOptionInited = true;
			_TipOptionCache = ActionReadHelper.ReadCommonTip_TipOption(Instance);
			return _TipOptionCache;
		}
	}

	public virtual int? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public virtual string? Token => Instance.Token;

	public static CommonTip Create(ICommonTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CommonTip
		{
			Instance = instance.Value
		};
	}
}

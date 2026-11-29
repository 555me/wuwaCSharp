using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayMontage : ActionParams
{
	private IPlayMontage Instance;

	private IActionMontage? _ActionMontageCache;

	private bool _ActionMontageInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual IActionMontage ActionMontage
	{
		get
		{
			if (_ActionMontageInited)
			{
				return _ActionMontageCache;
			}
			_ActionMontageInited = true;
			_ActionMontageCache = IActionMontage.Create(Instance.ActionMontage);
			return _ActionMontageCache;
		}
	}

	public virtual string? ExpressionMontage => Instance.ExpressionMontage;

	public virtual string? MouthSequence => Instance.MouthSequence;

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

	public static PlayMontage Create(IPlayMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayMontage
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkEffectPlay : ITalkEffectActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectPlay Instance;

	private ITalkCommonEffect? _EffectCache;

	private bool _EffectInited;

	public override ETalkEffectActionType Type => (ETalkEffectActionType)Instance.Type;

	public virtual ITalkCommonEffect Effect
	{
		get
		{
			if (_EffectInited)
			{
				return _EffectCache;
			}
			_EffectInited = true;
			_EffectCache = ITalkCommonEffect.Create(Instance.Effect);
			return _EffectCache;
		}
	}

	public virtual bool? KeepPlay
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepPlay;
		}
	}

	public virtual string? EffectKey => Instance.EffectKey;

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static ITalkEffectPlay Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkEffectPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkEffectPlay
		{
			Instance = instance.Value
		};
	}
}

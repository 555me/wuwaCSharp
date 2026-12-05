using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMaskTransition : ILevelSequenceTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMaskTransition Instance;

	private IEaseData? _FadeInCache;

	private bool _FadeInInited;

	private IEaseData? _FadeOutCache;

	private bool _FadeOutInited;

	public override ELevelSequenceTransition Type => (ELevelSequenceTransition)Instance.Type;

	public override float? Duration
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

	public virtual ETransitionMask Mask => (ETransitionMask)Instance.Mask;

	public virtual IEaseData? FadeIn
	{
		get
		{
			if (_FadeInInited)
			{
				return _FadeInCache;
			}
			_FadeInInited = true;
			_FadeInCache = IEaseData.Create(Instance.FadeIn);
			return _FadeInCache;
		}
	}

	public virtual IEaseData? FadeOut
	{
		get
		{
			if (_FadeOutInited)
			{
				return _FadeOutCache;
			}
			_FadeOutInited = true;
			_FadeOutCache = IEaseData.Create(Instance.FadeOut);
			return _FadeOutCache;
		}
	}

	public static IMaskTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.IMaskTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMaskTransition
		{
			Instance = instance.Value
		};
	}
}

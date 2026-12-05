using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkCommonEffect : ITalkEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkCommonEffect Instance;

	private IAbsolutePos2? _Pos2Cache;

	private bool _Pos2Inited;

	public override ETalkEffectType Type => (ETalkEffectType)Instance.Type;

	public virtual string Path => Instance.Path;

	public virtual IAbsolutePos2 Pos2
	{
		get
		{
			if (_Pos2Inited)
			{
				return _Pos2Cache;
			}
			_Pos2Inited = true;
			_Pos2Cache = IAbsolutePos2.Create(Instance.Pos2);
			return _Pos2Cache;
		}
	}

	public virtual bool? StartFromLoop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartFromLoop;
		}
	}

	public static ITalkCommonEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkCommonEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkCommonEffect
		{
			Instance = instance.Value
		};
	}
}

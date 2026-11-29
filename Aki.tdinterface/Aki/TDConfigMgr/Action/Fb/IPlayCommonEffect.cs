using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayCommonEffect : PlayEffect2
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayCommonEffect Instance;

	private Aki.TDConfigMgr.Action.IBasePos2 _Pos2Cache;

	private bool _Pos2Inited;

	public override EEffectType Type => (EEffectType)Instance.Type;

	public override string Path => Instance.Path;

	public virtual Aki.TDConfigMgr.Action.IBasePos2 Pos2
	{
		get
		{
			if (_Pos2Inited)
			{
				return _Pos2Cache;
			}
			_Pos2Inited = true;
			_Pos2Cache = ActionReadHelper.ReadIPlayCommonEffect_Pos2(Instance);
			return _Pos2Cache;
		}
	}

	public virtual float? DestroyTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DestroyTime;
		}
	}

	public virtual bool? PlayEffectEnd
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PlayEffectEnd;
		}
	}

	public static IPlayCommonEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayCommonEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayCommonEffect
		{
			Instance = instance.Value
		};
	}
}

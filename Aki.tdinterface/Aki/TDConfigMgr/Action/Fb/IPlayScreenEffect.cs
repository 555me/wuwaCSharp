using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayScreenEffect : PlayEffect2
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayScreenEffect Instance;

	public override EEffectType Type => (EEffectType)Instance.Type;

	public override string Path => Instance.Path;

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

	public virtual string? BindSubScreenKey => Instance.BindSubScreenKey;

	public static IPlayScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayScreenEffect
		{
			Instance = instance.Value
		};
	}
}

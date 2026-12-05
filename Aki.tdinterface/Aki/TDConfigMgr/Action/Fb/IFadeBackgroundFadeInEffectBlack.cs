using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeInEffectBlack : IFadeBackgroundFadeInEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectBlack Instance;

	public override EFadeBackgroundFadeInEffectType Type => (EFadeBackgroundFadeInEffectType)Instance.Type;

	public virtual EFadeInScreenShowType FadeColor => (EFadeInScreenShowType)Instance.FadeColor;

	public virtual float? FadeInTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FadeInTime;
		}
	}

	public virtual float? FadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FadeOutTime;
		}
	}

	public static IFadeBackgroundFadeInEffectBlack Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffectBlack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectBlack
		{
			Instance = instance.Value
		};
	}
}

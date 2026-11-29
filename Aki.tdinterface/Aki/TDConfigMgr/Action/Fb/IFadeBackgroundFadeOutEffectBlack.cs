using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeOutEffectBlack : IFadeBackgroundFadeOutEffectTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectBlack Instance;

	public override EFadeBackgroundFadeOutEffectType Type => (EFadeBackgroundFadeOutEffectType)Instance.Type;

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

	public static IFadeBackgroundFadeOutEffectBlack Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffectBlack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectBlack
		{
			Instance = instance.Value
		};
	}
}

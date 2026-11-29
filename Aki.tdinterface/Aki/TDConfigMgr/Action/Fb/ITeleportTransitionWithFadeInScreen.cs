using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithFadeInScreen : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithFadeInScreen Instance;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual EFadeInScreenShowType? ScreenType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EFadeInScreenShowType)Instance.ScreenType;
		}
	}

	public static ITeleportTransitionWithFadeInScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithFadeInScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithFadeInScreen
		{
			Instance = instance.Value
		};
	}
}

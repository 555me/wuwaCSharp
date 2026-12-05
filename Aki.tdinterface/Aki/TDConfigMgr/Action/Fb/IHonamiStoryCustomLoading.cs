using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHonamiStoryCustomLoading : ISpecialCustomLoadingOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryCustomLoading Instance;

	public override ESpecialCustomLoadingType Type => (ESpecialCustomLoadingType)Instance.Type;

	public virtual int LoadingId => Instance.LoadingId;

	public static IHonamiStoryCustomLoading Create(Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryCustomLoading? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHonamiStoryCustomLoading
		{
			Instance = instance.Value
		};
	}
}
